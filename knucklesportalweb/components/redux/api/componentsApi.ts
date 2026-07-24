import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import type { Component } from "../../types/component";

export const componentsApi = createApi({
  reducerPath: "componentsApi",
  baseQuery: fetchBaseQuery({
    baseUrl: import.meta.env.VITE_API_URL ?? "http://localhost:5245",
  }),
  endpoints: (builder) => ({
    getComponents: builder.query<Component[], void>({
      query: () => "/api/components",
    }),
  }),
});

export const { useGetComponentsQuery } = componentsApi;
