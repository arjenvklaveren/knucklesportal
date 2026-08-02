import IconAlertCircle from "@justeattakeaway/pie-icons-react/dist/IconAlertCircle";
import { PieButton } from "@justeattakeaway/pie-webc/react/button";
import { PieCard } from "@justeattakeaway/pie-webc/react/card";
import { PieSpinner } from "@justeattakeaway/pie-webc/react/spinner";
import { PieTag } from "@justeattakeaway/pie-webc/react/tag";
import { DashboardSearchBar } from "./components/DashboardSearchBar.jsx";

export function ExperimentalPage() {
  return (
    <section className="min-h-screen bg-slate-50 p-8 text-slate-950">
      <div className="mx-auto max-w-5xl">
        <div className="mb-8 flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
          <div>
            <p className="text-sm font-medium uppercase tracking-wide text-orange-600">
              PIE integration check
            </p>
            <h1 className="mt-2 text-3xl font-semibold tracking-tight">
              Experimental
            </h1>
            <p className="mt-3 max-w-2xl text-slate-600">
              This experimental page demonstrates PIE Web Components, PIE CSS,
              PIE icons, and Tailwind utilities working together in the Vite
              React shell.
            </p>
          </div>

          <PieTag variant="success">Packages loaded</PieTag>
        </div>

        <div className="mb-6">
          <DashboardSearchBar />
        </div>

        <div className="grid gap-6 lg:grid-cols-[1.4fr_0.8fr]">
          <PieCard padding="f" variant="outline">
            <div className="flex flex-col gap-6">
              <div className="flex items-start gap-4">
                <div
                  className="rounded-full bg-orange-100 p-3 text-orange-600"
                  aria-hidden="true"
                >
                  <IconAlertCircle className="size-6" size="l" />
                </div>
                <div>
                  <h2 className="text-xl font-semibold">PIE React wrappers</h2>
                  <p className="mt-2 text-sm leading-6 text-slate-600">
                    The card, tag, button, and spinner in this panel are loaded
                    from <code>@justeattakeaway/pie-webc/react/*</code>.
                  </p>
                </div>
              </div>

              <div className="grid gap-4 rounded-xl border border-slate-200 bg-white p-4 sm:grid-cols-3">
                <div>
                  <p className="text-sm text-slate-500">Web Components</p>
                  <p className="mt-1 text-2xl font-semibold">4</p>
                </div>
                <div>
                  <p className="text-sm text-slate-500">Icon source</p>
                  <p className="mt-1 text-2xl font-semibold">PIE</p>
                </div>
                <div>
                  <p className="text-sm text-slate-500">Styling</p>
                  <p className="mt-1 text-2xl font-semibold">CSS + TW</p>
                </div>
              </div>

              <div className="flex flex-wrap items-center gap-3">
                <PieButton variant="primary" size="small-productive">
                  Give us feedback
                </PieButton>
                <PieButton variant="inverse" size="small-productive">
                  Join our slack
                </PieButton>
                <PieButton variant="primary">Label</PieButton>
              </div>
            </div>
          </PieCard>

          <PieCard padding="e" variant="outline">
            <div className="flex h-full flex-col justify-between gap-6">
              <div>
                <h2 className="text-xl font-semibold">PIE CSS</h2>
                <p className="mt-2 text-sm leading-6 text-slate-600">
                  <code>@justeattakeaway/pie-css</code> is imported globally so
                  PIE design tokens and component support styles are available.
                </p>
              </div>

              <div className="flex items-center gap-3 rounded-xl bg-slate-950 p-4 text-white">
                <PieSpinner size="small" variant="inverse" />
                <span className="text-sm font-medium">
                  Spinner rendered from a PIE React wrapper
                </span>
              </div>
            </div>
          </PieCard>
        </div>
      </div>
    </section>
  );
}
