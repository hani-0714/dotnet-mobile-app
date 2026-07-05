using Cbt.Application.Abstractions;
using Cbt.Application.DTOs;
using Cbt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cbt.Application.Services;

public sealed class ContentService(IApplicationDbContext db) : IContentService
{
    public async Task<LegalContentResponse> GetPrivacyPolicyAsync(string lang, CancellationToken cancellationToken = default)
    {
        var language = NormalizeLang(lang);
        var doc = await db.LegalDocuments.FirstOrDefaultAsync(
            d => d.IsActive && d.Language == language && d.DocumentType == DocumentType.Privacy, cancellationToken)
            ?? throw new Common.AppException(Common.ErrorCodes.ValidationFailed, "Privacy policy not found.", 404);
        return new LegalContentResponse(doc.Id, doc.Version, doc.Content);
    }

    public async Task<LegalContentResponse> GetTermsAsync(string lang, CancellationToken cancellationToken = default)
    {
        var language = NormalizeLang(lang);
        var doc = await db.LegalDocuments.FirstOrDefaultAsync(
            d => d.IsActive && d.Language == language && d.DocumentType == DocumentType.Terms, cancellationToken)
            ?? throw new Common.AppException(Common.ErrorCodes.ValidationFailed, "Terms not found.", 404);
        return new LegalContentResponse(doc.Id, doc.Version, doc.Content);
    }

    public async Task<IReadOnlyList<PromotionDto>> GetPromotionsAsync(string lang, CancellationToken cancellationToken = default)
    {
        var language = NormalizeLang(lang);
        return await db.Promotions
            .Where(p => p.IsActive && p.Language == language)
            .OrderBy(p => p.SortOrder)
            .Select(p => new PromotionDto(p.Id, p.Title, p.Subtitle, p.ImageUrl, p.Category))
            .ToListAsync(cancellationToken);
    }

    private static string NormalizeLang(string lang) => lang is "ms" or "my" ? "ms" : "en";
}
