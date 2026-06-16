using FluentValidation;
using ITVarlikTakip.Application.Dtos;

namespace ITVarlikTakip.Application.Validators;

public class VarlikOlusturValidator : AbstractValidator<VarlikOlusturDto>
{
    public VarlikOlusturValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(256);
        RuleFor(x => x.EnvanterNo).NotEmpty().MaximumLength(64);
        RuleFor(x => x.KategoriId).NotEmpty();
        RuleFor(x => x.DurumId).NotEmpty();
    }
}

public class VarlikGuncelleValidator : AbstractValidator<VarlikGuncelleDto>
{
    public VarlikGuncelleValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(256);
        RuleFor(x => x.EnvanterNo).NotEmpty().MaximumLength(64);
        RuleFor(x => x.KategoriId).NotEmpty();
        RuleFor(x => x.DurumId).NotEmpty();
    }
}

public class GirisValidator : AbstractValidator<GirisIstegi>
{
    public GirisValidator()
    {
        RuleFor(x => x.Eposta).NotEmpty().EmailAddress();
        RuleFor(x => x.Sifre).NotEmpty().MinimumLength(6);
    }
}
