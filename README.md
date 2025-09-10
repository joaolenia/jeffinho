# Funcionamento de Rede Detalhado

Este documento descreve como funciona a comunicação em rede do aplicativo, destacando os protocolos utilizados, portas configuráveis, endereços IP e a relação com o modelo **ISO/OSI**.

---

## Protocolos e Portas

- **Protocolo:**  
  O aplicativo utiliza **TCP (Transmission Control Protocol)** para comunicação.  
  - Orientado à conexão 
  - Garante entrega confiável e ordenada 
  - Possui mecanismos de retransmissão de pacotes  

- **Portas:**  
  - Porta padrão: **8888**  
  - Portas customizáveis: o usuário pode especificar, por exemplo, **5001** ou **5002**.  
  - Essa flexibilidade é útil para testes em diferentes ambientes.  

---

## Endereços IP

O aplicativo utiliza endereços IP em dois contextos principais:

- **Endereço para Escuta (Servidor):**  
  Usa `IPAddress.Any`, permitindo escutar em qualquer endereço disponível na máquina local.  
  ➝ Isso permite receber mensagens de qualquer dispositivo da rede (local ou externo).

- **Endereço de Destino (Cliente):**  
  O usuário deve fornecer o IP do destinatário.  
  ➝ Exemplo: `127.0.0.1` (loopback), usado para **testes internos** na própria máquina.  

---

##  Aplicação no Modelo ISO/OSI

O **modelo ISO/OSI** possui 7 camadas. O aplicativo interage com várias delas:

### Camada 7 – Aplicação
- Onde a aplicação de mensagens reside.  
- Interface para digitar, enviar e receber mensagens.  

### Camada 6 – Apresentação
- Responsável pela **codificação e decodificação** das mensagens.  
- Utiliza **UTF-8** para suportar caracteres especiais.  

### Camada 5 – Sessão
- Gerencia a **criação e encerramento das conexões**.  
- A classe `Comunicador` inicia/paralisa o servidor e controla conexões com clientes.  

### Camada 4 – Transporte
- O núcleo do projeto.  
- Implementação do protocolo **TCP**.  
- Garante comunicação confiável com base em **IP + Porta**.  

### Camada 3 – Rede
- Utiliza o **endereço IP** para identificar o destinatário.  

---

## Camadas Gerenciadas pelo Sistema Operacional

As camadas inferiores são abstraídas e gerenciadas pelo sistema/hardware:

- **Camada 2 – Enlace de Dados**  
- **Camada 1 – Física**

O aplicativo confia nelas para a **transmissão física dos dados** pela rede.

---

## Resumo

- Comunicação confiável via **TCP/IP**  
- Porta padrão: **8888**, com opção de personalização  
- Escuta em todos os endereços disponíveis (`IPAddress.Any`)  
- Suporte a mensagens locais e externas  
- Estrutura alinhada ao **modelo ISO/OSI**  

---
