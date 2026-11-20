using FluentValidation;

namespace GenbaseGoldReports.Application.Features.Sales.Commands.UpdateMetalSalesFixing
{
    public class UpdateMetalSalesFixingCommandValidator : AbstractValidator<UpdateMetalSalesFixingCommand>
    {
        public UpdateMetalSalesFixingCommandValidator()
        {
            RuleFor(x => x.Brncode)
                .NotEmpty().WithMessage("Branch code is required.")
                .MaximumLength(4);

            RuleFor(x => x.Divcode)
                .NotEmpty().WithMessage("Division code is required.")
                .MaximumLength(4);

            RuleFor(x => x.Doctype)
                .NotEmpty().WithMessage("Document type is required.")
                .MaximumLength(6);

            RuleFor(x => x.Docno)
                .GreaterThan(0).WithMessage("Document number must be greater than zero.");

            RuleFor(x => x.Docdate)
                .NotEmpty().WithMessage("Document date is required.");

            RuleFor(x => x.Partycode)
                .NotEmpty().WithMessage("Party code is required.")
                .MaximumLength(6);

            RuleFor(x => x.Partyname)
                .MaximumLength(85)
                .When(x => !string.IsNullOrEmpty(x.Partyname));

            RuleFor(x => x.Curr)
                .NotEmpty().WithMessage("Currency is required.")
                .MaximumLength(3);

            RuleFor(x => x.Currrate)
                .GreaterThan(0).WithMessage("Currency rate must be greater than zero.");

            RuleFor(x => x.Gozrate)
                .GreaterThan(0).WithMessage("Fixing rate must be greater than zero.");

            RuleFor(x => x.Lines)
                .NotEmpty().WithMessage("At least one fixing line is required.");

            RuleFor(x => x.Refdocno)
                .MaximumLength(8)
                .WithMessage("Reference number cannot exceed 8 characters.")
                .When(x => !string.IsNullOrEmpty(x.Refdocno));

            RuleForEach(x => x.Lines).ChildRules(line =>
            {
                line.RuleFor(l => l.Stkcode)
                    .NotEmpty().WithMessage("Item code is required.")
                    .MaximumLength(55);

                line.RuleFor(l => l.Grqty)
                    .GreaterThan(0).WithMessage("Gross weight must be greater than zero.");

                line.RuleFor(l => l.Apurity)
                    .InclusiveBetween(0.001m, 1.000m).WithMessage("Purity must be between 0.001 and 1.000.");

                line.RuleFor(l => l.Mtltaxrate)
                    .GreaterThanOrEqualTo(0).WithMessage("Metal tax rate cannot be negative.");
            });
        }
    }
}
