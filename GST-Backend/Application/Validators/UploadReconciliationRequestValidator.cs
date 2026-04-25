using FluentValidation;
using GSTRecon.Application.DTOs;

namespace GSTRecon.Application.Validators;

public sealed class UploadReconciliationRequestValidator : AbstractValidator<UploadReconciliationRequestDto>
{
    private static readonly string[] AllowedFileTypes = [".csv", ".xlsx", ".json"];

    public UploadReconciliationRequestValidator()
    {
        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(x => x.FileType)
            .Must(fileType => AllowedFileTypes.Contains(fileType, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Allowed file types are .csv, .xlsx, and .json.");

        RuleFor(x => x.ReturnType)
            .NotEmpty()
            .Must(value => value is "GSTR2A" or "GSTR2B" or "GSTR1" or "PurchaseRegister" or "SalesRegister");

        RuleFor(x => x.FileSizeInBytes)
            .GreaterThan(0)
            .LessThanOrEqualTo(25 * 1024 * 1024);
    }
}
