import { useState } from "react";
import IconSearch from "@justeattakeaway/pie-icons-react/dist/IconSearch";
import { PieTextInput } from "@justeattakeaway/pie-webc/react/text-input";

export function DashboardSearchBar() {
  const [query, setQuery] = useState("");

  /** @param {InputEvent} event */
  function handleInput(event) {
    const target = /** @type {(EventTarget & { value?: string }) | null} */ (event.target);
    setQuery(target?.value ?? "");
  }

  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-4 shadow-sm">
      <label className="mb-2 block text-sm font-medium text-slate-700">
        Search dashboard components
      </label>
      <PieTextInput
        name="dashboard-search"
        placeholder="Search cards, icons, or PIE components"
        value={query}
        inputmode="search"
        size="large"
        onInput={handleInput}
      >
        <IconSearch
          slot="trailingIcon"
          size="l"
          className="text-slate-500"
          aria-hidden="true"
        />
      </PieTextInput>
      <p className="mt-2 text-sm text-slate-500">
        Uses <code>PieTextInput</code> with a PIE search icon in the
        <code> trailingIcon</code> slot.
      </p>
    </div>
  );
}
