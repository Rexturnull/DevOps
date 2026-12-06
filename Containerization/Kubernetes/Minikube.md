Minikube
===
🔙 [MENU README](../../README.md)

> 本文章使用 Podman 當容器引擎，不是 Docker Desktop，驅動要指定 `podman`

# Install
```bash
brew install minikube

# start podman machine first, then minikube with the podman driver
podman machine start
minikube start --driver=podman
```
```bash
kubectl get nodes
kubectl get namespaces
kubectl get pods
kubectl get pods -A 
kubectl get services -A 
```

<img src="./_src/Minikube-Initial-Output.png" width="600" alt="kubectl output right after minikube start" />

<img src="./_src/Minikube-Initial.drawio.svg" width="1000" alt="Minikube cluster right after start" />



# k8s practice

<img src="./_src/Minikube-Practice.drawio.svg" width="560" alt="Practice resources in two namespaces" />

練習專案放在 [k8s-practice/](k8s-practice)：`app/` 是 .NET demo app，`k8s/` 是對應的 YAML。兩個 Namespace 各建一組相同的資源，方便比較 Pod 與 Deployment 的差異，也用來測試跨 Namespace 的連線。

- **ns1**
  - cm1、secret1
  - po1 → po1-svc
  - deploy1 → deploy1-svc
  - ing1
- **ns2**
  - cm2、secret2
  - po2 → po2-svc
  - deploy2 → deploy2-svc
  - ing2

## Container Build
```bash
podman build -t k8s-demo-app:latest ./k8s-practice/app

podman images

podman run --rm -p 8080:8080 \
  -e MESSAGE="local test" \
  -e USERNAME="rex" \
  -e PASSWORD="local-test-password" \
  k8s-demo-app:latest

curl http://localhost:8080/
```
```bash
# confirm after stop: --rm means the container is auto-removed once stopped
podman ps
podman ps -a
podman stop <container-name-or-id>
podman image prune
```

## Step-by-Step Deploy
ns1 先一步步部署，每建一種資源就觀察結果
```bash
# 1. Build Image
minikube image build -t k8s-demo-app:latest ./k8s-practice/app

# 2. Namespace
kubectl apply -f k8s-practice/k8s/ns1.yaml
kubectl get namespaces

# 3. ConfigMap & Secret (read by the Pod at startup, must exist first)
kubectl apply -f k8s-practice/k8s/cm1.yaml
kubectl apply -f k8s-practice/k8s/secret1.yaml
kubectl get configmap,secret -n ns1

# 4. Pod
kubectl apply -f k8s-practice/k8s/po1.yaml
kubectl get pods -n ns1
kubectl port-forward -n ns1 pod/po1 8080:8080
# open another terminal and curl localhost:8080
```
```bash
# 5. Service for the Pod
kubectl apply -f k8s-practice/k8s/po1-svc.yaml
kubectl get svc -n ns1

# 6. Deployment: you'll see 3 deploy1-xxxxx Pods
kubectl apply -f k8s-practice/k8s/deploy1.yaml
kubectl get pods -n ns1

# self-healing: delete any deploy1 Pod and the Deployment immediately replaces it
kubectl delete pod -n ns1 <deploy1-xxxxx>
kubectl get pods -n ns1

# 7. Service for the Deployment
kubectl apply -f k8s-practice/k8s/deploy1-svc.yaml
```

## Deploy All at Once
ns2 直接整個資料夾一次部署，已存在的 ns1 資源不會被重建。

```bash
# Namespace must exist first, otherwise cm2.yaml 
# (sorted before ns2.yaml) can't find ns2
kubectl apply -f k8s-practice/k8s/ns2.yaml
kubectl apply -f k8s-practice/k8s/

kubectl get all -n ns1
kubectl get all -n ns2
```
```bash
# ClusterIP is internal only: port-forward for testing, Ingress in practice.
kubectl port-forward -n ns2 svc/deploy2-svc 8080:80
```


## Ingress
```bash
minikube addons enable ingress

kubectl get pods -n ingress-nginx

# Ingress Rule
kubectl apply -f k8s-practice/k8s/ing1.yaml
kubectl get ingress -n ns1

kubectl apply -f k8s-practice/k8s/ing2.yaml
kubectl get ingress -n ns2

# podman driver: cluster IP isn't reachable from macOS; tunnel exposes Ingress on 127.0.0.1 (keeps running, may ask for sudo)
minikube ssh -- "sudo iptables -P FORWARD ACCEPT"
minikube tunnel
```
```bash
curl http://localhost/po1
curl http://localhost/po2


curl http://localhost/deploy1
curl http://localhost/deploy2
for i in 1 2 3 4 5 6; do curl -s http://localhost/deploy1 | head -1; done
```

## Pod Conneection
```bash
# same Namespace: short name
curl "http://localhost/po1/?url=http://deploy1-svc"

# cross-Namespace: <service>.<namespace>
curl "http://localhost/po1/?url=http://deploy2-svc.ns2"
# K8s dns rule
curl "http://localhost/po1/?url=http://deploy2-svc.ns2.svc.cluster.local"

# reverse direction
curl "http://localhost/po2/?url=http://deploy1-svc.ns1"
```