import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import type { Component } from "../../types/component";

const apiBaseUrl = import.meta.env.VITE_API_URL || "/api";

export const componentsApi = createApi({
  reducerPath: "componentsApi",
  baseQuery: fetchBaseQuery({
    baseUrl: apiBaseUrl,
  }),
  endpoints: (builder) => ({
    getComponents: builder.query<Component[], void>({
      query: () => "/components",
    }),
  }),
});

export const { useGetComponentsQuery } = componentsApi;
