// Validações e máscaras para formulários

document.addEventListener('DOMContentLoaded', function() {
    // Máscaras de entrada
    aplicarMascaras();

    // Validação de formulários
    validarFormularios();

    // Validação em tempo real
    validacaoTempoReal();
});

// Aplicar máscaras de entrada
function aplicarMascaras() {
    // Máscara de CPF
    const cpfInputs = document.querySelectorAll('input[name="CPF"]');
    cpfInputs.forEach(input => {
        input.addEventListener('input', function(e) {
            let value = e.target.value.replace(/\D/g, '');
            if (value.length <= 11) {
                value = value.replace(/(\d{3})(\d)/, '$1.$2');
                value = value.replace(/(\d{3})(\d)/, '$1.$2');
                value = value.replace(/(\d{3})(\d{1,2})$/, '$1-$2');
                e.target.value = value;
            }
        });
    });

    // Máscara de CEP
    const cepInputs = document.querySelectorAll('input[name="CEP"]');
    cepInputs.forEach(input => {
        input.addEventListener('input', function(e) {
            let value = e.target.value.replace(/\D/g, '');
            if (value.length <= 8) {
                value = value.replace(/(\d{5})(\d)/, '$1-$2');
                e.target.value = value;
            }
        });
    });

    // Máscara de Telefone
    const telefoneInputs = document.querySelectorAll('input[name="Telefone"]');
    telefoneInputs.forEach(input => {
        input.addEventListener('input', function(e) {
            let value = e.target.value.replace(/\D/g, '');
            if (value.length <= 11) {
                value = value.replace(/(\d{2})(\d)/, '($1) $2');
                value = value.replace(/(\d{5})(\d)/, '$1-$2');
                e.target.value = value;
            }
        });
    });

    // Forçar letras maiúsculas no Estado
    const estadoInputs = document.querySelectorAll('input[name="Estado"]');
    estadoInputs.forEach(input => {
        input.addEventListener('input', function(e) {
            e.target.value = e.target.value.toUpperCase();
        });
    });
}

// Validar formulários
function validarFormularios() {
    const formCadastro = document.getElementById('formCadastro');

    if (formCadastro) {
        formCadastro.addEventListener('submit', function(e) {
            let isValid = true;

            // Validar CPF
            const cpf = document.querySelector('input[name="CPF"]').value;
            if (!validarCPF(cpf)) {
                mostrarErro('CPF', 'CPF inválido');
                isValid = false;
            }

            // Validar idade mínima (18 anos)
            const dataNascimento = document.querySelector('input[name="DataNascimento"]').value;
            if (!validarIdadeMinima(dataNascimento, 18)) {
                mostrarErro('DataNascimento', 'Você deve ter no mínimo 18 anos');
                isValid = false;
            }

            // Validar senhas iguais
            const senha = document.querySelector('input[name="Senha"]').value;
            const confirmarSenha = document.querySelector('input[name="ConfirmarSenha"]').value;
            if (senha !== confirmarSenha) {
                mostrarErro('ConfirmarSenha', 'As senhas não coincidem');
                isValid = false;
            }

            // Validar força da senha
            if (!validarForcaSenha(senha)) {
                mostrarErro('Senha', 'A senha deve ter no mínimo 6 caracteres');
                isValid = false;
            }

            if (!isValid) {
                e.preventDefault();
            }
        });
    }
}

// Validação em tempo real
function validacaoTempoReal() {
    // Validar CPF em tempo real
    const cpfInputs = document.querySelectorAll('input[name="CPF"]');
    cpfInputs.forEach(input => {
        input.addEventListener('blur', function(e) {
            const cpf = e.target.value;
            if (cpf && !validarCPF(cpf)) {
                mostrarErro('CPF', 'CPF inválido');
            } else {
                limparErro('CPF');
            }
        });
    });

    // Validar email em tempo real
    const emailInputs = document.querySelectorAll('input[name="Email"]');
    emailInputs.forEach(input => {
        input.addEventListener('blur', function(e) {
            const email = e.target.value;
            if (email && !validarEmail(email)) {
                mostrarErro('Email', 'Email inválido');
            } else {
                limparErro('Email');
            }
        });
    });

    // Validar senhas iguais em tempo real
    const confirmarSenhaInput = document.querySelector('input[name="ConfirmarSenha"]');
    if (confirmarSenhaInput) {
        confirmarSenhaInput.addEventListener('blur', function(e) {
            const senha = document.querySelector('input[name="Senha"]').value;
            const confirmarSenha = e.target.value;
            if (confirmarSenha && senha !== confirmarSenha) {
                mostrarErro('ConfirmarSenha', 'As senhas não coincidem');
            } else {
                limparErro('ConfirmarSenha');
            }
        });
    }
}

// Validar CPF
function validarCPF(cpf) {
    cpf = cpf.replace(/\D/g, '');

    if (cpf.length !== 11) return false;

    // Verifica se todos os dígitos são iguais
    if (/^(\d)\1+$/.test(cpf)) return false;

    // Validação do primeiro dígito verificador
    let soma = 0;
    for (let i = 0; i < 9; i++) {
        soma += parseInt(cpf.charAt(i)) * (10 - i);
    }
    let resto = 11 - (soma % 11);
    let digitoVerificador1 = resto >= 10 ? 0 : resto;

    if (digitoVerificador1 !== parseInt(cpf.charAt(9))) return false;

    // Validação do segundo dígito verificador
    soma = 0;
    for (let i = 0; i < 10; i++) {
        soma += parseInt(cpf.charAt(i)) * (11 - i);
    }
    resto = 11 - (soma % 11);
    let digitoVerificador2 = resto >= 10 ? 0 : resto;

    return digitoVerificador2 === parseInt(cpf.charAt(10));
}

// Validar email
function validarEmail(email) {
    const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return regex.test(email);
}

// Validar idade mínima
function validarIdadeMinima(dataNascimento, idadeMinima) {
    const hoje = new Date();
    const nascimento = new Date(dataNascimento);
    let idade = hoje.getFullYear() - nascimento.getFullYear();
    const mes = hoje.getMonth() - nascimento.getMonth();

    if (mes < 0 || (mes === 0 && hoje.getDate() < nascimento.getDate())) {
        idade--;
    }

    return idade >= idadeMinima;
}

// Validar força da senha
function validarForcaSenha(senha) {
    return senha.length >= 6;
}

// Mostrar erro
function mostrarErro(campo, mensagem) {
    const input = document.querySelector(`input[name="${campo}"]`);
    if (input) {
        const errorSpan = input.parentElement.querySelector('.text-danger');
        if (errorSpan) {
            errorSpan.textContent = mensagem;
        } else {
            const span = document.createElement('span');
            span.className = 'text-danger';
            span.textContent = mensagem;
            input.parentElement.appendChild(span);
        }
        input.classList.add('is-invalid');
    }
}

// Limpar erro
function limparErro(campo) {
    const input = document.querySelector(`input[name="${campo}"]`);
    if (input) {
        const errorSpan = input.parentElement.querySelector('.text-danger');
        if (errorSpan && errorSpan.textContent !== '' && !errorSpan.hasAttribute('data-valmsg-for')) {
            errorSpan.textContent = '';
        }
        input.classList.remove('is-invalid');
    }
}
