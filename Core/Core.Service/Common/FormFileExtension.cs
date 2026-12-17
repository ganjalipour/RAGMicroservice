//using Microsoft.AspNetCore.Http;
//namespace PNext.Domain.Common;

//public static class IFormFileExtension
//{
//	public static async Task<Document> ToDocumentAsync(this IFormFile file)
//	{
//		byte[] content;
//		using (var ms = new MemoryStream()) {
//			await file.CopyToAsync(ms);
//			content = ms.ToArray();
//		}

//		return new Document()
//		{
//			CreateDate = DateTime.UtcNow,
//			ContentType = file.ContentType,
//			//OriginalFileName = file.FileName,
//			Size = content.Length,
//			Content = new DocumentContent()
//			{
//				Value = content
//			},
//		};
//	}
//}
