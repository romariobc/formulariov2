# Sistema de Formulário de Identificação

## Descrição
Sistema de formulário de identificação desenvolvido com **C# POO** no backend e **HTML/CSS** no frontend, aplicando conceitos de Programação Orientada a Objetos e padrões de desenvolvimento.

## Tecnologias Utilizadas
- **Backend**: C# .NET 8.0 com ASP.NET Core MVC
- **Frontend**: HTML5, CSS3, JavaScript
- **Arquitetura**: MVC (Model-View-Controller)

## Conceitos de POO Aplicados

### 1. **Abstração**
- Classe abstrata `Pessoa` que define a estrutura base para usuários
- Interfaces `IUsuarioService`, `IIdentificacaoService`, `IUsuarioRepository`, `IIdentificacaoRepository`

### 2. **Encapsulamento**
- Propriedades com modificadores de acesso adequados
- Métodos privados para lógica interna das classes
- Validações encapsuladas dentro dos modelos

### 3. **Herança**
- Classe `Usuario` herda de `Pessoa`
- Reaproveitamento de código e extensão de funcionalidades

### 4. **Polimorfismo**
- Métodos virtuais e abstratos (`ValidarIdentificacao`, `FormatarDados`)
- Sobrescrita de métodos na classe derivada
- Implementação de interfaces

### 5. **Princípios SOLID**
- **S**ingle Responsibility: Cada classe tem uma responsabilidade única
- **O**pen/Closed: Classes abertas para extensão, fechadas para modificação
- **L**iskov Substitution: Substituição de classes base por derivadas
- **I**nterface Segregation: Interfaces específicas e coesas
- **D**ependency Inversion: Injeção de dependência via interfaces

## Estrutura do Projeto

```
FormularioIdentificacao/
├── Controllers/          # Controladores MVC
│   ├── UsuarioController.cs
│   └── HomeController.cs
├── Models/               # Modelos de dados (POO)
│   ├── Pessoa.cs        # Classe abstrata base
│   ├── Usuario.cs       # Herança de Pessoa
│   ├── Identificacao.cs # Composição com Usuario
│   ├── LoginViewModel.cs
│   └── CadastroViewModel.cs
├── Services/             # Camada de serviços
│   ├── IUsuarioService.cs
│   ├── UsuarioService.cs
│   ├── IIdentificacaoService.cs
│   └── IdentificacaoService.cs
├── Data/                 # Camada de dados (Repository Pattern)
│   ├── IUsuarioRepository.cs
│   ├── UsuarioRepository.cs
│   ├── IIdentificacaoRepository.cs
│   └── IdentificacaoRepository.cs
├── Views/                # Views (HTML/Razor)
│   ├── Shared/
│   │   └── _Layout.cshtml
│   └── Usuario/
│       ├── Login.cshtml
│       ├── Cadastro.cshtml
│       └── Perfil.cshtml
├── wwwroot/              # Arquivos estáticos
│   ├── css/
│   │   └── styles.css
│   └── js/
│       └── validacao.js
├── Program.cs            # Configuração da aplicação
└── appsettings.json      # Configurações
```

## Funcionalidades

### 1. **Cadastro de Usuário**
- Formulário completo com validações
- Campos: Nome, CPF, RG, Data de Nascimento, Email, Telefone, Endereço, Cidade, Estado, CEP, Senha
- Validações client-side e server-side
- Máscaras de entrada (CPF, CEP, Telefone)
- Validação de CPF
- Verificação de idade mínima (18 anos)
- Confirmação de senha

### 2. **Login**
- Autenticação por email e senha
- Validação de identificação do usuário
- Registro de último acesso
- Opção "Lembrar-me"

### 3. **Perfil do Usuário**
- Exibição de dados pessoais
- Informações de contato
- Endereço completo
- Status da conta
- Validação de identificação

### 4. **Validações**
- CPF válido (algoritmo completo)
- Email válido
- Senhas coincidentes
- Campos obrigatórios
- Formatos específicos (CEP, telefone)
- Validação em tempo real

## Como Executar

### Pré-requisitos
- .NET 8.0 SDK ou superior
- Visual Studio 2022, VS Code ou Rider

### Passos

1. **Clone o repositório**
```bash
git clone <url-do-repositorio>
cd formulariov2
```

2. **Restaurar dependências**
```bash
dotnet restore
```

3. **Executar a aplicação**
```bash
dotnet run
```

4. **Acessar no navegador**
```
https://localhost:5001
ou
http://localhost:5000
```

## Exemplos de Uso dos Conceitos de POO

### Abstração e Herança
```csharp
// Classe abstrata Pessoa
public abstract class Pessoa
{
    public abstract bool ValidarIdentificacao();
}

// Usuario herda de Pessoa
public class Usuario : Pessoa
{
    public override bool ValidarIdentificacao()
    {
        // Implementação específica
    }
}
```

### Encapsulamento
```csharp
public class Usuario : Pessoa
{
    private string senha;

    public int CalcularIdade() // Lógica encapsulada
    {
        int idade = DateTime.Now.Year - DataNascimento.Year;
        if (DateTime.Now.DayOfYear < DataNascimento.DayOfYear)
            idade--;
        return idade;
    }
}
```

### Polimorfismo
```csharp
// Método virtual na classe base
public virtual string FormatarDados()
{
    return $"Nome: {NomeCompleto}, CPF: {CPF}";
}

// Sobrescrita na classe derivada
public override string FormatarDados()
{
    return base.FormatarDados() + $", Email: {Email}";
}
```

### Injeção de Dependência
```csharp
public class UsuarioController : Controller
{
    private readonly IUsuarioService _usuarioService;

    // Inversão de dependência
    public UsuarioController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }
}
```

## Recursos de Segurança
- Validação de dados no cliente e servidor
- Proteção contra CSRF (AntiForgeryToken)
- Sanitização de entradas
- Validação de CPF
- Senhas com requisitos mínimos

## Melhorias Futuras
- Integração com banco de dados (Entity Framework Core)
- Criptografia de senhas (BCrypt/Hash)
- Autenticação JWT
- Upload de documentos
- Verificação de documentos por OCR
- Autenticação de dois fatores
- Recuperação de senha por email

## Autor
Desenvolvido aplicando conceitos de POO com C# e ASP.NET Core MVC

## Licença
Este projeto é de código aberto e está disponível para fins educacionais.
