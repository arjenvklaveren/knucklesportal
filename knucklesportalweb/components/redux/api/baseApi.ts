import { fetchBaseQuery } from "@reduxjs/toolkit/query/react";

const apiOrigin = import.meta.env.VITE_API_URL?.replace(/\/$/, "");

export const apiBaseUrl = apiOrigin ? `${apiOrigin}/api` : "/api";

export const apiBaseQuery = fetchBaseQuery({
  baseUrl: apiBaseUrl,
});
