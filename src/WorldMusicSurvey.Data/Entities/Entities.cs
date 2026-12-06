namespace WorldMusicSurvey.Data.Entities;

/// <summary>Audit columns shared by every table. Both are stored in UTC.</summary>
public abstract class AuditedEntity
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>A country or area of the survey, e.g. "United States".</summary>
public class Region : AuditedEntity
{
    public int Id { get; set; }
    /// <summary>File-name stem used by the corpus, e.g. "american_music". Natural key.</summary>
    public required string Stem { get; set; }
    public required string Label { get; set; }
    /// <summary>Position in the survey's build order, 1-based.</summary>
    public int SortOrder { get; set; }
    public List<Installment> Installments { get; set; } = [];
}

/// <summary>One narrative file within a region, e.g. installment 3 "RECORDING_GOLDEN_AGE".</summary>
public class Installment : AuditedEntity
{
    public int Id { get; set; }
    public int RegionId { get; set; }
    public Region Region { get; set; } = null!;
    public int Number { get; set; }
    public required string Era { get; set; }
    /// <summary>First year covered. Null when unstated or open-ended ("before EndYear").</summary>
    public int? StartYear { get; set; }
    /// <summary>Last year covered. Null with a StartYear means up to the present.</summary>
    public int? EndYear { get; set; }
    /// <summary>Repo-relative path of the narrative .md file. Natural key.</summary>
    public required string SourceFile { get; set; }
    public List<Section> Sections { get; set; } = [];
}

/// <summary>A "## heading" within an installment, with its intro prose.</summary>
public class Section : AuditedEntity
{
    public int Id { get; set; }
    public int InstallmentId { get; set; }
    public Installment Installment { get; set; } = null!;
    public required string Title { get; set; }
    public string Intro { get; set; } = "";
    /// <summary>Position within the installment, 1-based.</summary>
    public int SortOrder { get; set; }
    public List<Track> Tracks { get; set; } = [];
}

/// <summary>One "- Title — Artist" line.</summary>
public class Track : AuditedEntity
{
    public int Id { get; set; }
    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;
    public required string Title { get; set; }
    /// <summary>Empty for traditional pieces.</summary>
    public string Artist { get; set; } = "";
    public bool IsTraditional { get; set; }
    /// <summary>Line in the source .md file. With the installment, the natural key.</summary>
    public int LineNumber { get; set; }
}
