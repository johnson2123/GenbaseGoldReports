using FluentValidation;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateCurrencyReceipt
{
    public class UpdateCurrencyReceiptCommandValidator : AbstractValidator<UpdateCurrencyReceiptCommand>
    {
        public UpdateCurrencyReceiptCommandValidator()
        {
            RuleFor(x => x.Brncode).NotEmpty().MaximumLength(4);
            RuleFor(x => x.Docno).GreaterThan(0);
            RuleFor(x => x.Partycode).NotEmpty().MaximumLength(6);
            RuleFor(x => x.Currcode).NotEmpty().MaximumLength(3);
            RuleFor(x => x.Currrate).GreaterThan(0);
            RuleFor(x => x.Lines).NotEmpty().WithMessage("At least one receipt line is required.");

            RuleForEach(x => x.Lines).ChildRules(line =>
            {
                line.RuleFor(l => l.Accode).NotEmpty().MaximumLength(6);
                line.RuleFor(l => l.Lcamount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
                line.RuleFor(l => l.Taxamt).GreaterThanOrEqualTo(0);
            });
        }
    }
}
