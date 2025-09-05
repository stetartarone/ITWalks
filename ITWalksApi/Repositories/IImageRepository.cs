using ITWalksApi.Modelli.Dominio;
using System.Net;

namespace ITWalksApi.Repositories
{
    public interface IImageRepository
    {
        Task<Image>Upload(Image image);
    }
}
