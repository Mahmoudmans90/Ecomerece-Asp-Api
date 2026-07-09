using AutoMapper;
using Ecomerece.Application.Dto_s.Product;
using Ecomerece.Domain.Entities.Product;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Profiles
{
    public class PictureUrlResolver(IOptions<UrlSettings> options) : IValueResolver<Product, ProductDto, string>
    {
        public string? Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl))
            {
                return null;
            }
            var pasepath = options.Value.BaseUrl.TrimEnd("/");
            var imgpath = source.PictureUrl.TrimStart("/");
            return $"{pasepath}/Files/{imgpath}";
        }
    }
    public class UrlSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
    }
}
