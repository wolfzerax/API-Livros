# syntax=docker/dockerfile:1

FROM node:20-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build

# Verificar se os arquivos foram gerados
RUN ls -la /app/dist/library-frontend/ && ls -la /app/dist/library-frontend/browser/

FROM nginx:stable-alpine AS production
RUN rm -rf /usr/share/nginx/html/*

# Copiar arquivos do build
COPY --from=build /app/dist/library-frontend/browser /usr/share/nginx/html/

# Copiar configuração do nginx
COPY docker/nginx/default.conf /etc/nginx/conf.d/default.conf

# Verificar se os arquivos foram copiados
RUN ls -la /usr/share/nginx/html/ && cat /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]