import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { ComponentsPage } from "./ComponentsPage.jsx";
import { useGetComponentsQuery } from "./redux/api/componentsApi.ts";

vi.mock("./redux/api/componentsApi.ts", () => ({
  useGetComponentsQuery: vi.fn(),
}));

describe("ComponentsPage", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it("renders components returned by the API hook", async () => {
    useGetComponentsQuery.mockReturnValue({
      data: [
        { id: "button", name: "Button", isImportant: true },
        { id: "card", name: "Card", isImportant: false },
      ],
      error: undefined,
      isLoading: false,
    });

    render(<ComponentsPage />);

    expect(
      screen.getByRole("heading", { level: 1, name: "Components" }),
    ).toBeInTheDocument();
    expect(screen.getByRole("heading", { level: 2, name: "Button" })).toBeInTheDocument();
    expect(screen.getByRole("heading", { level: 2, name: "Card" })).toBeInTheDocument();
    expect(screen.getByText("ID: button")).toBeInTheDocument();
    expect(screen.getByText("Important")).toBeInTheDocument();
    expect(screen.getByText("Optional")).toBeInTheDocument();

    await userEvent.click(screen.getByRole("heading", { level: 2, name: "Button" }));
  });
});
