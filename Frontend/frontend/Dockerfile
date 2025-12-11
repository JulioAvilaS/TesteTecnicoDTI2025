# Usa uma imagem oficial do Node.js baseada em Alpine (menor e mais rápida)
FROM node:lts-alpine

# Define o diretório de trabalho dentro do contêiner. 
# Deve corresponder ao caminho do volume no docker-compose, se houver.
WORKDIR /usr/src/app

# Copia os arquivos de definição de dependências
COPY package*.json ./

# Instala as dependências.
# Isso será cacheado pelo Docker, acelerando builds subsequentes.
# Se você tiver que rodar como root, use 'npm install --unsafe-perm'
RUN npm install

# O restante do código-fonte é tipicamente copiado via VOLUME no docker-compose
# para permitir o hot-reloading em desenvolvimento. 

# Expõe a porta que o servidor de desenvolvimento React usa (padrão)
EXPOSE 3000

# Comando para iniciar a aplicação (servidor de desenvolvimento)
# O script 'start' no seu package.json deve ser algo como 'react-scripts start'
CMD ["npm", "run", "dev"]