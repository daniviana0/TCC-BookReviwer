namespace BookReviewer.UI.Models;

public class ErrorViewModel
{
    public int StatusCode { get; set; } = 500;
    public string Title { get; set; } = "Algo deu errado";
    public string Message { get; set; } = "Ocorreu um erro inesperado. Tente novamente em instantes.";
    public string RequestId { get; set; }
}
