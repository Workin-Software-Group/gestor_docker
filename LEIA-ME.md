# Workin Gestor — deploy com Docker

Painel web (Blazor Server .NET 9). Não precisa instalar .NET no servidor, só Docker.

## 1. Configurar a URL da API

Crie um arquivo `.env` nesta pasta com a URL da API **vista de dentro do container**:

```
WORKIN_API_URL=https://SEU-DOMINIO-DA-API/api/v1
```

- Se a API roda no mesmo servidor em Docker, dá pra usar a rede dela: `http://api:8000/api/v1`
  (nesse caso, adicionar o serviço `gestor` na mesma rede da API, ex.: `workin_net`).

## 2. Subir

```
docker compose up -d --build
```

O painel fica em `http://SERVIDOR:8080`. Logs: `docker logs -f workin_gestor`

## 3. Nginx (obrigatório repassar WebSocket)

Blazor Server usa WebSocket (SignalR). Sem os headers abaixo a página abre mas os botões não funcionam:

```nginx
server {
    listen 443 ssl;
    server_name gestor.SEU-DOMINIO;
    # ssl_certificate ... (mesmos certificados/config da API)

    location / {
        proxy_pass http://127.0.0.1:8080;   # ou http://workin_gestor:8080 se o nginx estiver na mesma rede docker
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection "upgrade";
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_read_timeout 1h;
    }
}
```

Se rodar mais de uma instância do painel, usar sticky session (`ip_hash` no upstream).

## Observações

- O volume `gestor_keys` guarda as chaves de sessão; não apagar, senão todos os usuários são deslogados.
- O aviso `Failed to determine the https port for redirect` no log é normal: o HTTPS fica no nginx.
- Atualizar: substituir os arquivos e rodar `docker compose up -d --build` de novo.
