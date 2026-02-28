namespace WebProfile.Models;

public class PortfolioData
{
    public HeroData Hero { get; set; } = new();
    public AboutData About { get; set; } = new();
    public SkillsData Skills { get; set; } = new();
    public ExperienceData Experience { get; set; } = new();
    public EducationData Education { get; set; } = new();
    public ContactData Contact { get; set; } = new();
}

public class HeroData
{
    public string Greeting { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string LinkedInUrl { get; set; } = "";
    public List<string> Roles { get; set; } = [];
    public string Summary { get; set; } = "";
    public string ResumeFile { get; set; } = "";
    public List<StatItem> Stats { get; set; } = [];
}

public class StatItem
{
    public string Number { get; set; } = "";
    public string Label { get; set; } = "";
}

public class AboutData
{
    public string SectionNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public List<string> Paragraphs { get; set; } = [];
    public List<InfoCard> InfoCards { get; set; } = [];
}

public class InfoCard
{
    public string Icon { get; set; } = "";
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
}

public class SkillsData
{
    public string SectionNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public List<SkillCategory> Categories { get; set; } = [];
}

public class SkillCategory
{
    public string Icon { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> Tags { get; set; } = [];
}

public class ExperienceData
{
    public string SectionNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public List<Position> Positions { get; set; } = [];
}

public class Position
{
    public string Role { get; set; } = "";
    public string Date { get; set; } = "";
    public List<CompanyEntry> Entries { get; set; } = [];
}

public class CompanyEntry
{
    public string Company { get; set; } = "";
    public string Location { get; set; } = "";
    public List<string> Responsibilities { get; set; } = [];
}

public class EducationData
{
    public string SectionNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public List<EducationEntry> Entries { get; set; } = [];
}

public class EducationEntry
{
    public string Icon { get; set; } = "";
    public string Degree { get; set; } = "";
    public string School { get; set; } = "";
    public string Date { get; set; } = "";
}

public class ContactData
{
    public string SectionNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
    public List<ContactLink> Links { get; set; } = [];
}

public class ContactLink
{
    public string Icon { get; set; } = "";
    public string Href { get; set; } = "";
    public string Label { get; set; } = "";
    public bool External { get; set; }
}
