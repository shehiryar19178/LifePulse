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
                sh "docker build -t \:latest ."
            }
        }

        stage('Deploy Container') {
            steps {
                echo 'Restarting LifePulse API container on lifepulse-net...'
                sh '''
                    docker stop  || true
                    docker rm  || true
                    docker run -d --name  --network  -p 8080:8080 \
                      -e "ConnectionStrings__SupabaseDb=Host=lifepulse-db;Port=5432;Database=lifepulse;Username=postgres;Password=shehiryar@123" \
                      :latest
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
