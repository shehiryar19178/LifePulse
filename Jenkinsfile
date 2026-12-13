pipeline {
    agent any

    environment {
        IMAGE_NAME = "lifepulse-api"
        CONTAINER_NAME = "lifepulse-api"
        NETWORK_NAME = "lifepulse-net"
    }

    stages {
        stage('Checkout Source Code') {
            steps {
                echo 'Cloning LifePulse repository from GitHub...'
                checkout scm
            }
        }

        stage('Build Docker Image') {
            steps {
                echo 'Building multi-stage ASP.NET 10.0 Docker image...'
                sh 'docker build -t ${IMAGE_NAME}:latest .'
            }
        }

        stage('Deploy Container') {
            steps {
                echo 'Restarting LifePulse API container on lifepulse-net...'
                sh '''
                    docker stop ${CONTAINER_NAME} || true
                    docker rm ${CONTAINER_NAME} || true
                    docker run -d --name ${CONTAINER_NAME} --network ${NETWORK_NAME} -p 8080:8080 \
                      -e "ConnectionStrings__SupabaseDb=Host=lifepulse-db;Port=5432;Database=lifepulse;Username=postgres;Password=shehiryar@123" \
                      ${IMAGE_NAME}:latest
                '''
            }
        }

        stage('Verify Deployment') {
            steps {
                echo 'Verifying running containers...'
                sh 'docker ps --filter "name=lifepulse"'
            }
        }
    }
}
