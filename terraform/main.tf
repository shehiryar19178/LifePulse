terraform {
  required_providers {
    docker = {
      source  = "kreuzwerker/docker"
      version = "~> 3.0.1"
    }
  }
}

provider "docker" {}

resource "docker_network" "lifepulse_net" {
  name = "lifepulse-tf-network"
}

resource "docker_container" "lifepulse_api" {
  name  = "lifepulse-api-tf"
  image = "lifepulse-api:latest"
  ports {
    internal = 8080
    external = 8085
  }
  networks_advanced {
    name = docker_network.lifepulse_net.name
  }
}
