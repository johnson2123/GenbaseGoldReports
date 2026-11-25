using FluentValidation;

namespace GenbaseGoldReports.Application.Features.Purchases.Commands.UpdateMetalPurchaseFixing
{
    public class UpdateMetalPurchaseFixingCommandValidator : AbstractValidator<UpdateMetalPurchaseFixingCommand>
    {
        public UpdateMetalPurchaseFixingCommandValidator()
        {
            RuleFor(x => x.Brncode).NotEmpty().MaximumLength(4);
            RuleFor(x => x.Divcode).NotEmpty().MaximumLength(4);
            RuleFor(x => x.Doctype).NotEmpty().MaximumLength(6);
            RuleFor(x => x.Docno).GreaterThan(0);
            RuleFor(x => x.Partycode).NotEmpty().MaximumLength(6);
            RuleFor(x => x.Refdocno).MaximumLength(8).WithMessage("Reference Doc No cannot exceed 8 characters.");
            RuleFor(x => x.Lines).NotEmpty().WithMessage("At least one line item is required.");

            RuleForEach(x => x.Lines).ChildRules(line =>
            {
                line.RuleFor(l => l.Stkcode).NotEmpty().MaximumLength(55);
                line.RuleFor(l => l.Grqty).GreaterThan(0);
                line.RuleFor(l => l.Apurity).GreaterThanOrEqualTo(0);
            });
        }
    }
}
