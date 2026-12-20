# Anexo 2 — Arquitectura Cloud en AWS y Gestión SDLC en Azure DevOps

Entregables de arquitectura cloud y liderazgo técnico para el escalamiento de la plataforma logística de **50 envíos/min** a picos sostenidos de **5.000 envíos/min** con respuesta síncrona `< 500 ms` y facturación electrónica asíncrona ante un proveedor externo inestable (DIAN).

## Contenido

1. [01-diagrama-arquitectura-aws.md](./01-diagrama-arquitectura-aws.md) — **Diagrama único de arquitectura en AWS** (VPC segmentada, flujo síncrono `< 500 ms`, flujo asíncrono con Transactional Outbox + SQS/DLQ + Step Functions, custodia inmutable en S3 y observabilidad end-to-end).
2. [02-adr-decisiones-arquitectura.md](./02-adr-decisiones-arquitectura.md) — **ADR (Architecture Decision Record)** de 1 página justificando el enfoque híbrido (ECS Fargate + Lambda/Step Functions) frente a Lambda-only, EKS y EC2/ASG en costo, escalabilidad, complejidad operativa y resiliencia.
3. [03-hoja-ruta-sdlc-azure-devops.md](./03-hoja-ruta-sdlc-azure-devops.md) — **Hoja de Ruta de Liberación (SDLC)** diligenciada para un equipo de 4 desarrolladores (2 Backend .NET + 2 Frontend Angular) en Azure DevOps (`DEV → QA → PROD`).
