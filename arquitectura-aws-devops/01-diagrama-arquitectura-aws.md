# 1. Diagrama de Arquitectura en AWS (Solución Única Propuesta)

## Resumen del Flujo

* **Flujo Síncrono (`< 500 ms` incluso a `5.000 envíos/min` ≈ `84 TPS`):** El operador accede al SPA Angular 22 servido por **CloudFront + S3 (OAC)** protegido por **AWS WAF**. Las peticiones de venta entran por **ALB** hacia **ECS Fargate (.NET 10)** en subredes privadas, leen tarifas cacheadas en **ElastiCache (Valkey/Redis)**, liquidan en Dominio y ejecutan una **única transacción ACID** en **Aurora Multi-AZ (vía RDS Proxy)** insertando el `Envio` (consecutivo `SEQUENCE`) y el evento en la tabla **Transactional Outbox**. El backend responde `< 500 ms` con el `NumeroRemesa`.
* **Flujo Asíncrono (Cero Pérdida + Integración DIAN Inestable 3–10 s):** Un relay lee la tabla Outbox hacia **EventBridge**, que realiza *fan-out* en dos ramas desacopladas e idempotentes por `NumeroRemesa`:
  1. **Custodia de Guía/Remesa:** `SQS Remesa (+ DLQ)` → `Lambda PDF Remesa (.NET 10)` → `S3` con **Object Lock (WORM)**, cifrado **SSE-KMS** y **Lifecycle Policies**.
  2. **Facturación DIAN + PDF Factura + Notificación (secuencial garantizada):** `SQS Facturación (+ DLQ)` → **AWS Step Functions** orquesta: (a) invocación a **DIAN** con **Exponential Backoff + Jitter** y concurrencia acotada para no saturar al proveedor, (b) generación del PDF oficial de **Factura a nombre del remitente** y custodia inmutable en `S3`, y (c) envío de notificación vía **Amazon SES (Email)** y/o **Amazon SNS (SMS)** **únicamente tras validación exitosa**. Ante caídas prolongadas de DIAN, el evento pasa a la **DLQ** disparando alarma en **CloudWatch** para **DLQ Redrive** al restablecerse el servicio.

## Diagrama de Arquitectura Completa (AWS)

![Arquitectura AWS — Plataforma Logística Inter Rapidísimo](./arquitectura-aws-inter-rapidisimo.jpg)

<details>
<summary>Ver fuente del diagrama en Mermaid</summary>

```mermaid
flowchart TB
    User["Operador / E-Commerce"] --> R53["Route 53 (DNS HTTPS)"]
    R53 --> WAF["AWS WAF (Protección Perimetral)"]
    WAF --> CF["Amazon CloudFront (CDN)"]

    CF -->|"SPA Angular 22"| S3Web["Amazon S3 (Static Hosting privado con OAC)"]
    CF -->|"/api/* (Flujo Síncrono < 500 ms)"| ALB["Application Load Balancer (ALB)"]

    subgraph VPC["Amazon VPC (2+ Availability Zones)"]
        subgraph PubSub["Subredes Públicas (AZ-a / AZ-b)"]
            ALB
            NAT["NAT Gateway (Salida controlada a DIAN)"]
        end

        subgraph AppSub["Subredes Privadas de Aplicación (AZ-a / AZ-b)"]
            ECS["Amazon ECS con Fargate (.NET 10 API REST)\nAuto Scaling CPU/RequestCount + Min 2 tareas valle"]
            OutboxRelay["Outbox Relay Worker / EventBridge Pipes\n(At-least-once, Cero pérdida)"]

            EB["Amazon EventBridge (Fan-out por Evento EnvioRegistrado)"]

            SQSRem["Amazon SQS (Cola Remesa PDF)"]
            DLQRem["SQS DLQ (Remesa)"]
            LamRem["AWS Lambda (.NET 10)\nGenerador PDF Remesa"]

            SQSFact["Amazon SQS (Cola Facturación DIAN)"]
            DLQFact["SQS DLQ (Facturación)"]
            SFN["AWS Step Functions\nOrquestador Resiliente (Exponential Backoff + Jitter)"]
            LamDian["AWS Lambda (.NET 10)\nCliente DIAN (Max Concurrency + Idempotencia)"]
            LamFact["AWS Lambda (.NET 10)\nGenerador PDF Factura (Remitente)"]
            LamNotif["AWS Lambda (.NET 10)\nNotificador Post-Validación"]
        end

        subgraph DataSub["Subredes Aisladas de Datos (AZ-a / AZ-b)"]
            Redis["Amazon ElastiCache (Redis/Valkey)\nCaché Tarifas y Catálogo Ciudades"]
            RDSProxy["Amazon RDS Proxy\nConnection Pooling para picos 5.000/min"]
            AuroraW["Amazon Aurora (Writer Multi-AZ)\nTablas Envios + Outbox + SEQUENCE"]
            AuroraR["Aurora Read Replica\nConsultas Grid de Reportes (Dapper)"]
        end
    end

    subgraph StorageNotify["Almacenamiento Inmutable, Externos y Notificaciones"]
        S3Docs["Amazon S3 Custodia PDFs\nObject Lock (WORM) + Versionado + SSE-KMS + Lifecycle Glacier"]
        DIAN["Proveedor Externo Facturación Electrónica (DIAN)\nLatencia 3-10s / Caídas intermitentes"]
        SES["Amazon SES (Email al Remitente)"]
        SNS["Amazon SNS (SMS al Remitente)"]
    end

    subgraph SecObs["Seguridad, Secretos y Observabilidad Transversal"]
        IAM["AWS IAM (Roles mínimo privilegio)"]
        Secrets["AWS Secrets Manager (BD, JWT, DIAN) + AWS KMS"]
        CW["Amazon CloudWatch (Logs JSON, Métricas p95, Alarmas DLQ)"]
        XRay["AWS X-Ray / OpenTelemetry\nTrazabilidad End-to-End por NumeroRemesa"]
    end

    %% Flujo Síncrono (< 500 ms)
    ALB --> ECS
    ECS -->|"Lectura tarifas < 5 ms"| Redis
    ECS -->|"Transacción ACID: Envio + Outbox"| RDSProxy
    RDSProxy --> AuroraW
    ECS -->|"Reportes Grid (solo lectura)"| AuroraR

    %% Flujo Asíncrono (Cero Pérdida)
    AuroraW -.->|"Poll/CDC tabla Outbox"| OutboxRelay
    OutboxRelay --> EB

    EB -->|"Rama A: Guía/Remesa"| SQSRem
    SQSRem --> LamRem
    SQSRem -.->|"Tras MaxReceiveCount"| DLQRem
    LamRem --> S3Docs

    EB -->|"Rama B: Facturación DIAN + Notificación"| SQSFact
    SQSFact --> SFN
    SQSFact -.->|"Fallo agotado"| DLQFact
    SFN -->|"1. Validar Factura (Retry Exp. Backoff)"| LamDian
    LamDian -->|"Salida vía NAT"| NAT
    NAT --> DIAN
    SFN -->|"2. Generar PDF Validado"| LamFact
    LamFact --> S3Docs
    SFN -->|"3. Notificar solo si DIAN validó"| LamNotif
    LamNotif --> SES
    LamNotif --> SNS

    %% Seguridad y Observabilidad
    ECS -.-> Secrets
    LamDian -.-> Secrets
    ECS -.-> XRay
    SFN -.-> XRay
    DLQFact -.->|"Alarma > 0 mensajes"| CW
    DLQRem -.->|"Alarma > 0 mensajes"| CW
    IAM -.-> AppSub
```

</details>

## Cómo se Garantiza Cada Requerimiento No Funcional

| Atributo de Calidad | Mecanismo Arquitectónico en AWS |
| :--- | :--- |
| **Latencia `< 500 ms` a `5.000/min`** | API síncrona en **ECS Fargate** (sin *cold starts*), tarifas en **ElastiCache**, pool de conexiones con **RDS Proxy**, lecturas de reportes aisladas en **Read Replica** y desacoplamiento inmediato de PDFs/DIAN/Notificaciones vía **Transactional Outbox**. |
| **Disponibilidad y Cero Pérdida** | **Transactional Outbox** en la misma transacción ACID del envío (evita el problema de *dual-write* BD vs. cola), **SQS + DLQ** con **Step Functions (Exponential Backoff + Jitter)**, **idempotencia por `NumeroRemesa`** y **DLQ Redrive** al volver DIAN. |
| **Seguridad y Red** | **VPC** en 2+ AZs con subredes aisladas para BD, **CloudFront + WAF + OAC**, cifrado TLS 1.2+ en tránsito y **KMS** en reposo (Aurora, SQS, S3), **S3 Object Lock (WORM)** para inmutabilidad legal, **Secrets Manager** y **IAM** mínimo privilegio. |
| **Observabilidad y Costos Valle** | **OpenTelemetry + AWS X-Ray** propagando `NumeroRemesa` como `CorrelationId` entre API, EventBridge, SQS y Lambdas; alarmas **CloudWatch** sobre latencia p95 y profundidad de DLQs; **Lambda/Step Functions escalan a costo `$0`** en valle nocturno y **ECS Fargate** baja a mínimo 2 tareas (+ **S3 Lifecycle** a Glacier para retención contable). |
