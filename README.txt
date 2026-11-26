# Laboratório Docker & Kubernetes com .NET

## 1. Objetivo

Desenvolver um projeto prático para aprender Docker, Docker Compose e Kubernetes, utilizando uma API REST em C#/.NET.

O foco é adquirir experiência com containerização, orquestração, redes, persistência, escalabilidade, resiliência, observabilidade e implantação de aplicações.

O projeto será desenvolvido progressivamente, começando com Docker local e evoluindo para Kubernetes e, futuramente, AWS EKS.

## 2. Ambiente de desenvolvimento

- **Sistema operacional:** Windows com Ubuntu no WSL2.
- **Linguagem:** C#.
- **Framework:** .NET 10.
- **Containers:** Docker Engine via Docker Desktop com integração WSL2.
- **Orquestração:** Kubernetes com Minikube.
- **Gerenciamento:** kubectl e, futuramente, Rancher.
- **Banco de dados:** PostgreSQL com Entity Framework Core.
- **Mensageria:** RabbitMQ.
- **Cloud (etapa futura):** AWS EKS.

Diretório sugerido: `~/labs/docker-k8s/`

## 3. Projeto principal — ProdutosApi

Criar uma API REST para gerenciamento de produtos.

### Funcionalidades previstas

- Cadastrar produtos.
- Consultar produtos.
- Atualizar produtos.
- Excluir produtos.
- Persistir informações no PostgreSQL.
- Publicar eventos de produtos cadastrados no RabbitMQ.
- Disponibilizar endpoints de health check.
- Implementar logs estruturados.

### Arquitetura desejada

API .NET → PostgreSQL

API .NET → RabbitMQ → Consumer .NET

Inicialmente, desenvolver uma API simples com dados em memória. Adicionar banco e mensageria conforme o avanço do laboratório.

## 4. Etapas de desenvolvimento

### Fase 1 — Docker básico

- [ ] Instalar e configurar Docker no Ubuntu/WSL2.
- [ ] Entender imagens e containers.
- [ ] Executar Nginx em um container.
- [ ] Praticar `docker run`, `ps`, `stop`, `start` e `rm`.
- [ ] Consultar logs e inspecionar containers.
- [ ] Compreender mapeamento de portas.

**Entrega:** conseguir administrar containers pelo terminal.

### Fase 2 — Docker com .NET

- [ ] Criar a ProdutosApi em .NET 10.
- [ ] Implementar endpoints REST básicos.
- [ ] Criar um Dockerfile.
- [ ] Aplicar multi-stage build.
- [ ] Criar o arquivo `.dockerignore`.
- [ ] Construir a imagem `produtos-api:v1`.
- [ ] Executar a API dentro de um container.
- [ ] Criar uma versão `v2` e substituir o container.

**Entrega:** API .NET funcionando no Docker.

### Fase 3 — Docker Compose

- [ ] Configurar PostgreSQL.
- [ ] Integrar Entity Framework Core.
- [ ] Implementar persistência dos produtos.
- [ ] Configurar RabbitMQ.
- [ ] Publicar eventos de cadastro de produtos.
- [ ] Implementar um Consumer para processar mensagens.
- [ ] Criar o arquivo `compose.yaml`.
- [ ] Configurar redes entre containers.
- [ ] Configurar volumes persistentes.
- [ ] Utilizar variáveis de ambiente e health checks.

**Entrega:** API, banco de dados, RabbitMQ e Consumer executando em containers separados.

### Fase 4 — Kubernetes básico

- [ ] Instalar Minikube no Ubuntu/WSL2.
- [ ] Instalar e configurar kubectl.
- [ ] Criar um Cluster Kubernetes local.
- [ ] Aprender Cluster, Node, Pod e ReplicaSet.
- [ ] Criar um Deployment para ProdutosApi.
- [ ] Criar um Service do tipo ClusterIP.
- [ ] Configurar e aplicar arquivos YAML.
- [ ] Executar múltiplas réplicas da API.
- [ ] Simular a exclusão de Pods.
- [ ] Observar a recuperação automática dos Pods.

**Entrega:** API .NET executando no Kubernetes local.

### Fase 5 — Kubernetes intermediário

- [ ] Configurar Liveness Probe.
- [ ] Configurar Readiness Probe.
- [ ] Utilizar ConfigMaps.
- [ ] Utilizar Secrets.
- [ ] Configurar CPU e memória com Requests e Limits.
- [ ] Implementar Rolling Updates.
- [ ] Testar Rollbacks.
- [ ] Investigar falhas como CrashLoopBackOff.
- [ ] Planejar a execução do banco e do RabbitMQ no laboratório Kubernetes.

**Entrega:** aplicação configurada para recuperação, atualização e gerenciamento de recursos.

### Fase 6 — Kubernetes avançado

- [ ] Configurar Horizontal Pod Autoscaler (HPA).
- [ ] Instalar Metrics Server.
- [ ] Simular aumento de carga.
- [ ] Configurar Ingress.
- [ ] Estudar comunicação entre Services e DNS interno.
- [ ] Aprender Helm Charts.
- [ ] Implementar métricas com Prometheus e Grafana.
- [ ] Estudar logs e traces com OpenTelemetry.
- [ ] Instalar Rancher e explorar o gerenciamento do Cluster.

**Entrega:** ambiente Kubernetes com escalabilidade, monitoramento e gerenciamento.

### Fase 7 — Cloud e DevOps (futura)

- [ ] Aprender os fundamentos do Amazon EKS.
- [ ] Entender ECR, IAM, VPC e Load Balancers.
- [ ] Criar um Cluster EKS para laboratório.
- [ ] Publicar a imagem Docker no Amazon ECR.
- [ ] Realizar o deploy da API no EKS.
- [ ] Implementar CI/CD com GitHub Actions.
- [ ] Estudar GitOps com Argo CD.
- [ ] Configurar observabilidade e gerenciamento de custos.

**Entrega:** aplicação implantada em Kubernetes na AWS.

## 5. Comandos principais

### Docker

- `docker build -t produtos-api:v1 .` — construir imagem.
- `docker ps` — listar containers ativos.
- `docker logs <container>` — consultar logs.
- `docker exec -it <container> sh` — acessar o terminal do container.
- `docker compose up -d --build` — subir os serviços.
- `docker compose down` — parar e remover os containers do Compose.

### Kubernetes

- `minikube start --driver=docker` — iniciar cluster local.
- `kubectl get nodes` — listar Nodes.
- `kubectl get pods` — listar Pods.
- `kubectl get deployments` — listar Deployments.
- `kubectl get services` — listar Services.
- `kubectl apply -f k8s.yaml` — aplicar configuração.
- `kubectl scale deployment produtos-api --replicas=3` — escalar a API.
- `kubectl logs <pod>` — consultar logs.
- `kubectl describe pod <pod>` — investigar o Pod.
- `kubectl rollout undo deployment/produtos-api` — reverter um Deployment.
- `minikube stop` — parar o cluster.

## 6. Critérios de conclusão

O laboratório estará concluído quando for possível:

- Criar e executar imagens Docker de aplicações .NET.
- Administrar múltiplos serviços com Docker Compose.
- Entender e configurar redes, volumes e variáveis de ambiente.
- Criar e administrar recursos Kubernetes via kubectl.
- Executar aplicações com múltiplas réplicas.
- Investigar falhas e realizar atualizações sem interrupção planejada.
- Configurar health checks, escalabilidade e observabilidade.
- Explicar a diferença entre ambientes locais e AWS EKS.

## 7. Status e continuidade

**Status inicial:** planejamento definido. As atividades não foram marcadas como concluídas, pois ainda precisam ser verificadas.

**Próxima tarefa:** iniciar a Fase 1, validando o Docker no Ubuntu WSL2 e executando o primeiro container Nginx.

**Orientação para continuidade:** ao retomar o desenvolvimento, verificar este README, identificar a primeira tarefa pendente e continuar a implementação a partir dela. Atualizar os checkboxes após cada atividade concluída e registrar comandos, erros encontrados e soluções.

**Objetivo final:** obter conhecimento prático de Docker e Kubernetes aplicável ao desenvolvimento e à operação de APIs .NET em ambientes corporativos.