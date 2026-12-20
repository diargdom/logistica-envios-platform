# ADR-001: Arquitectura Híbrida (ECS Fargate + Lambda/Step Functions + Transactional Outbox) para Escalamiento Logístico

* **Estado:** Aprobado (Propuesta Única para Comité Técnico)
* **Contexto:** Escalar la plataforma de admisión, liquidación y facturación (`.NET 10` + `Angular 22`) de una carga base de `50 envíos/min` a picos sostenidos de `5.000 envíos/min` (`~84 TPS`), garantizando latencia síncrona `< 500 ms`, cero pérdida de remesas/facturas ante un proveedor DIAN lento (`3–10 s`) e inestable, custodia legal inmutable de PDFs y optimización de costos en horario valle, operado por un equipo de **4 desarrolladores** (2 Backend .NET, 2 Frontend Angular).

---

## Decisión

Adoptar una **arquitectura híbrida orientada a eventos en AWS**:
1. **Plano Síncrono (`< 500 ms`):** API REST `.NET 10` en **Amazon ECS con Fargate** detrás de **CloudFront + WAF + ALB**, leyendo tarifas desde **ElastiCache** y escribiendo el envío junto con un registro **Transactional Outbox** en **Amazon Aurora Multi-AZ** (vía **RDS Proxy**), aislando las consultas del Grid de reportes en una **Read Replica**.
2. **Plano Asíncrono (Cero Pérdida):** **EventBridge + SQS/DLQ + AWS Step Functions + AWS Lambda (.NET 10)** separando la generación del PDF de la Remesa (paralelo) del flujo secuencial obligatorio **DIAN (con Exponential Backoff y concurrencia acotada) → PDF Factura validada (S3 Object Lock WORM) → Notificación SES/SNS**.

---

## Evaluación de Alternativas y Trade-offs

| Criterio | **Elegida: Híbrida (ECS Fargate API + Lambda/Step Functions)** | Alternativa 1: 100% Serverless (API Gateway + Lambda) | Alternativa 2: Amazon EKS (Kubernetes + KEDA) | Alternativa 3: EC2 + Auto Scaling Groups |
| :--- | :--- | :--- | :--- | :--- |
| **Latencia `< 500 ms` en picos** | **Óptima:** Fargate mantiene tareas calientes en `.NET 10` sin *cold starts* y con *target tracking* sobre `ALBRequestCount`. | Riesgo de *cold starts* en `.NET 10` durante saltos bruscos de 50 a 5.000/min (mitigable solo con *Provisioned Concurrency*, que encarece). | Buena, pero el escalado de nodos EC2 + pods tarda más en absorber picos abruptos si no hay sobreaprovisionamiento. | Lenta: el arranque de nuevas instancias EC2 tarda minutos ante picos súbitos. |
| **Costo en horario valle** | **Muy eficiente:** Workers en Lambda/Step Functions escalan a **\$0** en reposo nocturno; ECS baja a 2 tareas mínimas (1 por AZ) y S3 Lifecycle mueve PDFs antiguos a Glacier. | Mínimo en reposo, pero *Provisioned Concurrency* para garantizar `< 500 ms` anula el ahorro en la API. | **Alto costo fijo:** Control plane de EKS + nodos mínimos + addons de observabilidad/ingress. | Costo fijo de instancias ociosas y mantenimiento de SO/parches. |
| **Complejidad operativa (equipo de 4 devs)** | **Baja:** Sin gestión de servidores ni clusters; despliegues declarativos por imagen Docker (ECR) y funciones Lambda acotadas. | Baja en cómputo, pero requiere empaquetado/AOT cuidadoso en .NET y control fino de timeouts (29 s en API GW). | **Alta (Descartada):** Sobrecarga operativa desproporcionada para 4 desarrolladores sin equipo SRE dedicado (TCO desfavorable). | Media-Alta: gestión de AMIs, parches de seguridad y scripts de despliegue. |
| **Resiliencia ante DIAN inestable** | **Máxima:** `Transactional Outbox` evita pérdida por *dual-write*; `SQS` absorbe los `5.000/min`; `Step Functions` controla reintentos exponenciales y concurrencia hacia DIAN sin tumbarlo; `DLQ + CloudWatch` habilita *Redrive* controlado. | Requiere igualmente Outbox + SQS + Step Functions para no perder facturas ni saturar DIAN. | Requiere implementar y operar KEDA + políticas de reintento/backoff manualmente en código. | Riesgo alto de pérdida en memoria si una instancia muere procesando en background. |

---

## Riesgos Identificados y Mitigaciones

1. **Contención de conexiones y consecutivo en BD durante picos (`5.000/min`):**
   * *Mitigación:* **RDS Proxy** multiplexa conexiones evitando agotamiento en Aurora; el consecutivo usa `SEQUENCE` con `CACHE` configurado para eliminar bloqueos por fila; los reportes pesados van exclusivamente a **Read Replica**.
2. **Duplicidad de facturas o notificaciones (*at-least-once delivery*):**
   * *Mitigación:* Todos los consumidores (DIAN, PDF, SES/SNS) implementan **idempotencia estricta por `NumeroRemesa`**, verificando estado previo antes de emitir o notificar.
3. **Saturación del proveedor externo DIAN en picos:**
   * *Mitigación:* Limitar concurrencia del consumidor hacia DIAN (`MaximumConcurrency` en el *Event Source Mapping* / semáforo en Step Functions) mientras **SQS** actúa como amortiguador elástico sin impactar al operador en pantalla.
4. **Inconsistencia de caché en ElastiCache al actualizar tarifas:**
   * *Mitigación:* Invalidación por evento o TTL corto al modificar parámetros vía `PATCH` / administración, preservando la agilidad tarifaria exigida por el negocio.
