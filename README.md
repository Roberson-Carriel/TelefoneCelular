# Criando um Sistema e Abstraindo um Celular com POO em C#

## Descrição
Projeto da trilha .NET da DIO, usando **Programação Orientada a Objetos (POO)**.  
O objetivo é modelar um sistema de celulares, permitindo que diferentes marcas tenham comportamentos próprios.

---

## Estrutura do projeto

- **Models/Smartphone.cs** → classe abstrata com métodos gerais de um celular.
- **Models/Nokia.cs** → herda de Smartphone, implementa instalação de aplicativos.
- **Models/Iphone.cs** → herda de Smartphone, implementa instalação de aplicativos.
- **Program.cs** → cria instâncias de Nokia e iPhone e testa os métodos.

---

## Como executar

cd TelefoneCelular/TelefoneCelular
dotnet run

## Saída esperada:
  Testando Nokia:
  Realizando ligação...
  Recebendo ligação...
  Instalando o aplicativo WhatsApp no Nokia
  
  Testando iPhone:
  Realizando ligação...
  Recebendo ligação...
  Instalando o aplicativo Telegram no iPhone

## Autor
Roberson Carriel
