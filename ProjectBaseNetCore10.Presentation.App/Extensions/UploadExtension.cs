using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace ProjectBaseNetCore10.Presentation.App.Extensions
{
    public static class UploadExtension
    {
        public record Response(bool Success, string Error);

        public static async Task<Response> Upload(this IFormFile formFile, string path, string fileName, int? maxWidth = null, int? maxHeight = null)
        {
            Response response = Validate(formFile, fileName);
            if (!response.Success) return response;

            path = $"{Directory.GetCurrentDirectory()}\\wwwroot{path.Replace("/", "\\")}";
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

			string extension = Path.GetExtension(fileName).ToLowerInvariant();

			// Se for imagem, redimensiona antes de salvar
			if (IsImage(extension))
			{
				using var image = await Image.LoadAsync(formFile.OpenReadStream());

				// Redimensionamento só se maxWidth ou maxHeight forem informados
				if (maxWidth.HasValue || maxHeight.HasValue)
				{
					var resizeOptions = new ResizeOptions
					{
						Mode = ResizeMode.Max,
						Size = new Size(maxWidth ?? image.Width, maxHeight ?? image.Height)
					};

					image.Mutate(x => x.Resize(resizeOptions));
				}

				await image.SaveAsync(Path.Combine(path, fileName)); // salva imagem redimensionada
			}
			else
			{
				// Se não for imagem, apenas salva o arquivo
				using FileStream stream = new(Path.Combine(path, fileName), FileMode.Create);
				await formFile.CopyToAsync(stream);
			}

			return response;
		}

        #region private

        private static Response Validate<T>(T file, string fileName)
        {
            string[] validExtensions = new string[] { ".jpg", ".jpeg", ".png", ".svg", ".webp", ".pdf" };

            string extension = Path.GetExtension(fileName);
            if (!validExtensions.Contains(extension))
            {
                return new Response(false, $"Extensão de arquivo inválida");
            }

            if (file.GetType() == typeof(IFormFile))
            {
                IFormFile temp = (IFormFile)file;

                if (temp?.Length <= 0) return new Response(false, string.Empty);
                if (temp?.Length > 10000000)
                {
                    return new Response(false, $"O arquivo {temp.FileName} não pode ser maior que 10 MB (10240 KB).");
                }
            }

            return new Response(true, string.Empty);
        }

		private static bool IsImage(string extension)
		{
			return new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(extension);
		}

		#endregion private
	}
}
