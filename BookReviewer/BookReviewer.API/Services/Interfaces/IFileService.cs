namespace BookReviewer.API.Services.Interfaces;

public interface IFileService
{
    /// <summary>Valida e salva a imagem em wwwroot/img/{folder}. Retorna o caminho relativo (/img/folder/arquivo.ext).</summary>
    Task<string> SaveFileAsync(IFormFile file, string folder, string fieldName = "Imagem");

    /// <summary>Remove um arquivo salvo anteriormente (ignora caminhos vazios ou externos).</summary>
    void DeleteFile(string relativePath);

    /// <summary>Converte o caminho relativo em URL absoluta utilizável pelo frontend.</summary>
    string GetFileUrl(string relativePath);
}
