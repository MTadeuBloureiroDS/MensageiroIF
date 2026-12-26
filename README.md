# MensageiroIF

Sistema de comunicação cliente-servidor desenvolvido em C# como projeto acadêmico durante o curso Técnico em Informática do IFSP.

O MensageiroIF foi desenvolvido com o objetivo de aplicar conceitos de Programação Orientada a Objetos, arquitetura de software, separação de responsabilidades e comunicação entre aplicações.

## Funcionalidades

- Cadastro e autenticação de usuários.
- Listagem de usuários conectados.
- Envio e recebimento de mensagens privadas.
- Consulta ao histórico de conversas.
- Persistência de contas e mensagens em arquivos TXT.
- Validação de comandos e tratamento de erros.

## Tecnologias utilizadas

- **C#:** desenvolvimento da aplicação e implementação das regras de negócio.
- **Windows Forms:** construção da interface gráfica do cliente.
- **MSTest:** implementação de testes unitários.
- **Arquivos TXT:** armazenamento de contas, mensagens e históricos.

## Arquitetura do projeto

O sistema foi organizado em três partes principais:

- **Cliente:** aplicação Windows Forms responsável pela interface e interação com o usuário.
- **Servidor:** responsável pelo processamento dos comandos, gerenciamento de usuários e execução das operações solicitadas pelo cliente.
- **Biblioteca compartilhada:** reúne interfaces, classes, validações e mecanismos de persistência utilizados pelas demais partes do sistema.

A comunicação entre cliente e servidor é realizada por meio de arquivos TXT compartilhados, utilizados como caixas de mensagens. Essa abordagem permite a troca de informações entre as aplicações sem a utilização de sockets ou protocolos HTTP.

## Conceitos aplicados

Durante o desenvolvimento, foram trabalhados conceitos como:

- Programação Orientada a Objetos (POO).
- Interfaces e abstração.
- Injeção de dependências.
- Separação de responsabilidades.
- Desacoplamento entre componentes.
- Persistência de dados em arquivos.
- Testes unitários.

## Estrutura do projeto

```text
MensageiroIF/
├── Cliente/
├── Servidor/
├── MensageiroIF/
│   └── MensageiroIF.biblioteca/
├── MensageiroIF.Testes/
└── MensageiroIF.sln
```

## Observações

Este projeto foi desenvolvido com finalidade acadêmica e educacional, não sendo destinado à utilização em ambientes de produção.

O sistema utiliza arquivos locais compartilhados para a comunicação e persistência de dados.
