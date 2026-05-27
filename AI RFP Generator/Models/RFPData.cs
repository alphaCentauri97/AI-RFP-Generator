namespace RFPForge.Models;

public sealed record RFPData
{
    public string ProjectTitle { get; init; } = string.Empty;
    public string ClientName { get; init; } = string.Empty;
    public string ExecutiveSummary { get; init; } = string.Empty;
    public string Background { get; init; } = string.Empty;
    public string[] ScopeOfWork { get; init; } = [];
    public string[] TechnicalRequirements { get; init; } = [];
    public DeliverableItem[] Deliverables { get; init; } = [];
    public TimelineInfo Timeline { get; init; } = new();
    public string BudgetRange { get; init; } = string.Empty;
    public string[] EvaluationCriteria { get; init; } = [];
    public string SubmissionGuidelines { get; init; } = string.Empty;
    public string TermsAndConditions { get; init; } = string.Empty;
    public string[] Risks { get; init; } = [];
    public string[] Assumptions { get; init; } = [];
    public MilestoneItem[] Milestones { get; init; } = [];

    public sealed record DeliverableItem
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string DueWeek { get; init; } = string.Empty;
    }

    public sealed record TimelineInfo
    {
        public int TotalWeeks { get; init; }
        public TimelinePhase[] Phases { get; init; } = [];
    }

    public sealed record TimelinePhase
    {
        public string Phase { get; init; } = string.Empty;
        public string Weeks { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
    }

    public sealed record MilestoneItem
    {
        public string Name { get; init; } = string.Empty;
        public string Week { get; init; } = string.Empty;
        public string Deliverable { get; init; } = string.Empty;
    }
}
