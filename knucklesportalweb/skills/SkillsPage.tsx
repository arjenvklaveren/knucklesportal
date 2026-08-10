import { PieCard } from "@justeattakeaway/pie-webc/react/card.js";
import { useGetSkillsQuery } from "./redux/api/skillsApi.ts";

export function SkillsPage() {
  const { data: skills = [], error, isLoading } = useGetSkillsQuery();

  if (isLoading) {
    return <p className="p-8">Loading skills...</p>;
  }

  if (error) {
    return (
      <div className="p-8 text-red-600">
        <p>Unable to load skills.</p>
        <p className="mt-2 text-sm">{getErrorMessage(error)}</p>
      </div>
    );
  }

  return (
    <div className="flex flex-col gap-2 flex-1 p-6">
      {/* Header and label */}
      <div>
        <h1 className="text-3xl">Skills Hub</h1>
        <span>Browse and discover AI skills!</span>
      </div>

      {/* Explanation cards */}
      <PieCard variant="outline" className="flex-1">
        <h1 className="text-2xl">What are skills?</h1>
        <div className="text-base">
          Skills are reusable forms of instructions
        </div>
      </PieCard>

      <PieCard className="flex-1">
        <h1 className="text-sm p-2">How to add a new skill?</h1>
      </PieCard>

      {/* Skills cards */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {skills.map((skill) => (
          <PieCard>
            <h2 className="text-lg">{skill.name}</h2>
            <p>{skill.source}</p>
            <p>{skill.description}</p>
            <p>{skill.owner}</p>
          </PieCard>
        ))}
      </div>
    </div>
  );
}

function getErrorMessage(error: unknown) {
  if (typeof error === "object" && error !== null) {
    if ("data" in error) {
      return formatErrorValue(error.data);
    }

    if ("message" in error) {
      return formatErrorValue(error.message);
    }

    if ("error" in error) {
      return formatErrorValue(error.error);
    }
  }

  return formatErrorValue(error);
}

function formatErrorValue(value: unknown) {
  if (typeof value === "string") {
    return value;
  }

  if (value === undefined || value === null) {
    return "No error details were returned.";
  }

  return JSON.stringify(value);
}
