import { useGetComponentsQuery } from "./redux/api/componentsApi.ts";

export function ComponentsPage() {
  const { data: components = [], error, isLoading } = useGetComponentsQuery();

  if (isLoading) {
    return <p className="p-8">Loading components...</p>;
  }

  if (error) {
    return <p className="p-8 text-red-600">Unable to load components.</p>;
  }

  return (
    <section className="p-8">
      <h1 className="mb-6 text-2xl font-semibold">Components</h1>
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {components.map((component) => (
          <article
            className="rounded-lg border border-slate-200 bg-white p-4 shadow-sm"
            key={component.id}
          >
            <h2 className="font-medium text-slate-900">{component.name}</h2>
            <p className="mt-2 text-sm text-slate-500">ID: {component.id}</p>
            <p className="mt-2 text-sm text-slate-500">
              Created: {component.createdDate.slice(0, 10)}
            </p>
            <p className="mt-3 text-sm text-slate-700">
              {component.isImportant ? "Important" : "Optional"}
            </p>
          </article>
        ))}
      </div>
    </section>
  );
}
