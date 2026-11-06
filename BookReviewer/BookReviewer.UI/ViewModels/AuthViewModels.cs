using System.ComponentModel.DataAnnotations;

namespace BookReviewer.UI.ViewModels;

public class LoginVM
{
    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; }

    [Display(Name = "Senha")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Informe sua senha.")]
    public string Senha { get; set; }

    public string ReturnUrl { get; set; }
}

public class RegisterVM
{
    [Display(Name = "Nome")]
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 60 caracteres.")]
    public string Nome { get; set; }

    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; }

    [Display(Name = "Senha")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Crie uma senha.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    public string Senha { get; set; }

    [Display(Name = "Confirmar senha")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Confirme sua senha.")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
    public string ConfirmarSenha { get; set; }

    public string ReturnUrl { get; set; }
}
