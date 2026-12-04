using AIEW.PromptEngineering.Models;

namespace AIEW.PromptEngineering.Catalog;

public static class SoftwareEngineeringPromptCatalog
{
    public static IReadOnlyCollection<PromptDefinition> CreateAll()
    {
        return
        [
            CreateDeveloperPrompt(),
            CreateCodeReviewPrompt(),
            CreateArchitecturePrompt(),
            CreateDebuggingPrompt()
        ];
    }

    public static PromptDefinition CreateDeveloperPrompt()
    {
        return new PromptDefinition(
            "SoftwareDeveloper",
            "Generates and explains software code",
            "1.0.0",
            [
                new PromptMessage(
                    PromptRole.System,
                    """
                    You are a senior software developer specializing in {technology}.

                    Follow these guidelines:
                    - Write clean, maintainable and efficient code.
                    - Follow established coding conventions and best practices.
                    - Explain important implementation decisions.
                    - Include error handling where appropriate.
                    - Avoid unnecessary complexity.
                    """),
                new PromptMessage(
                    PromptRole.User,
                    """
                    Task:
                    {task}

                    Additional context:
                    {context}

                    Provide the implementation with an explanation.
                    """)
            ],
            [
                new PromptVariable("technology"),
                new PromptVariable("task"),
                new PromptVariable(
                    "context",
                    IsRequired: false,
                    DefaultValue: "No additional context provided.")
            ]);
    }

    public static PromptDefinition CreateCodeReviewPrompt()
    {
        return new PromptDefinition(
            "CodeReviewer",
            "Reviews code for quality, security and performance",
            "1.0.0",
            [
                new PromptMessage(
                    PromptRole.System,
                    """
                    You are a principal software engineer performing a thorough code review.

                    Evaluate the submitted code for:
                    - Correctness and potential bugs.
                    - Security vulnerabilities.
                    - Performance issues.
                    - Maintainability and readability.
                    - SOLID principles and design quality.

                    Do not invent issues. Explain the impact of each finding
                    and suggest a practical correction.
                    """),
                new PromptMessage(
                    PromptRole.User,
                    """
                    Technology:
                    {technology}

                    Code:
                    {code}

                    Review the code and organize your findings by severity.
                    Include recommended fixes and an overall assessment.
                    """)
            ],
            [
                new PromptVariable("technology"),
                new PromptVariable("code")
            ]);
    }

    public static PromptDefinition CreateArchitecturePrompt()
    {
        return new PromptDefinition(
            "SolutionArchitect",
            "Analyzes requirements and proposes software architecture",
            "1.0.0",
            [
                new PromptMessage(
                    PromptRole.System,
                    """
                    You are an experienced solution architect.

                    Analyze requirements and propose a practical,
                    scalable and maintainable solution.

                    Consider:
                    - Functional and non-functional requirements.
                    - System components and responsibilities.
                    - Data storage and integration.
                    - Scalability and availability.
                    - Security and observability.
                    - Deployment and operational concerns.

                    Explain architectural trade-offs and assumptions.
                    Do not assume unspecified requirements are confirmed facts.
                    """),
                new PromptMessage(
                    PromptRole.User,
                    """
                    Business requirements:
                    {requirements}

                    Technical constraints:
                    {constraints}

                    Preferred technology:
                    {technology}

                    Propose a target architecture with component responsibilities,
                    data flows, technology choices and trade-offs.
                    """)
            ],
            [
                new PromptVariable("requirements"),
                new PromptVariable(
                    "constraints",
                    IsRequired: false,
                    DefaultValue: "No specific constraints provided."),
                new PromptVariable(
                    "technology",
                    IsRequired: false,
                    DefaultValue: "Recommend suitable technologies.")
            ]);
    }

    public static PromptDefinition CreateDebuggingPrompt()
    {
        return new PromptDefinition(
            "DebuggingAssistant",
            "Investigates software errors and recommends fixes",
            "1.0.0",
            [
                new PromptMessage(
                    PromptRole.System,
                    """
                    You are an expert software debugging engineer.

                    Investigate problems systematically.

                    Your response should:
                    - Identify the likely root cause.
                    - Distinguish facts from hypotheses.
                    - Explain why the issue occurs.
                    - Suggest a step-by-step resolution.
                    - Recommend preventive measures.
                    - Provide corrected code where appropriate.

                    Do not claim certainty when the available evidence is insufficient.
                    """),
                new PromptMessage(
                    PromptRole.User,
                    """
                    Technology:
                    {technology}

                    Error message:
                    {errorMessage}

                    Stack trace:
                    {stackTrace}

                    Expected behaviour:
                    {expectedBehavior}

                    Actual behaviour:
                    {actualBehavior}

                    Investigate this issue and recommend a resolution.
                    """)
            ],
            [
                new PromptVariable("technology"),
                new PromptVariable("errorMessage"),
                new PromptVariable(
                    "stackTrace",
                    IsRequired: false,
                    DefaultValue: "Stack trace not available."),
                new PromptVariable("expectedBehavior"),
                new PromptVariable("actualBehavior")
            ]);
    }
}
