using FluentValidation;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateJournal
{
    public class UpdateJournalCommandValidator : AbstractValidator<UpdateJournalCommand>
    {
        public UpdateJournalCommandValidator()
        {
            RuleFor(x => x.Docno)
                .GreaterThan(0).WithMessage("Document number must be valid.");

            RuleFor(x => x.Brncode)
                .NotEmpty().WithMessage("Branch code is required.")
                .MaximumLength(4).WithMessage("Branch code must not exceed 4 characters.");

            RuleFor(x => x.Docdate)
                .NotEmpty().WithMessage("Document date is required.");

            RuleFor(x => x.Lines)
                .NotNull().WithMessage("Journal lines are required.")
                .Must(lines => lines != null && lines.Count >= 2)
                .WithMessage("A Journal Voucher must contain at least 2 lines.");

            RuleForEach(x => x.Lines).ChildRules(line =>
            {
                line.RuleFor(l => l.Accode)
                    .NotEmpty().WithMessage("Account code is required.")
                    .MaximumLength(6).WithMessage("Account code must not exceed 6 characters.");

                line.RuleFor(l => l.Drcr)
                    .NotEmpty().WithMessage("Debit/Credit selection is required.")
                    .Must(d => d == "Dr" || d == "Cr")
                    .WithMessage("Line side must be either 'Dr' or 'Cr'.");

                line.RuleFor(l => l.Mdrcr)
                    .NotEmpty().WithMessage("Metal Debit/Credit selection is required.")
                    .Must(m => m == "Dr" || m == "Cr")
                    .WithMessage("Metal line side must be either 'Dr' or 'Cr'.");

                line.RuleFor(l => l.Lcamount)
                    .GreaterThanOrEqualTo(0m).WithMessage("LC amount cannot be negative.");

                line.RuleFor(l => l.Puqty)
                    .GreaterThanOrEqualTo(0m).WithMessage("Pure weight cannot be negative.");
            });

            RuleFor(x => x)
                .Must(HaveBalancedMonetaryAmount)
                .WithMessage("Journal Voucher currency amounts are unbalanced. Total Debits must equal Total Credits.");

            RuleFor(x => x)
                .Must(HaveBalancedMetalWeight)
                .WithMessage("Journal Voucher metal pure weights are unbalanced. Total Metal Debits must equal Total Metal Credits.");
        }

        private static bool HaveBalancedMonetaryAmount(UpdateJournalCommand cmd)
        {
            if (cmd.Lines == null || cmd.Lines.Count == 0) return true;

            decimal drTotal = cmd.Lines
                .Where(l => string.Equals(l.Drcr, "Dr", StringComparison.OrdinalIgnoreCase))
                .Sum(l => l.Lctotalamt > 0m ? l.Lctotalamt : (l.Lcamount + l.Taxamt));

            decimal crTotal = cmd.Lines
                .Where(l => string.Equals(l.Drcr, "Cr", StringComparison.OrdinalIgnoreCase))
                .Sum(l => l.Lctotalamt > 0m ? l.Lctotalamt : (l.Lcamount + l.Taxamt));

            return Math.Abs(drTotal - crTotal) <= 0.01m;
        }

        private static bool HaveBalancedMetalWeight(UpdateJournalCommand cmd)
        {
            if (cmd.Lines == null || cmd.Lines.Count == 0) return true;

            decimal drWeight = cmd.Lines
                .Where(l => string.Equals(l.Mdrcr, "Dr", StringComparison.OrdinalIgnoreCase))
                .Sum(l => l.Puqty);

            decimal crWeight = cmd.Lines
                .Where(l => string.Equals(l.Mdrcr, "Cr", StringComparison.OrdinalIgnoreCase))
                .Sum(l => l.Puqty);

            return Math.Abs(drWeight - crWeight) <= 0.001m;
        }
    }
}
