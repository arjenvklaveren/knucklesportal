import { createApi } from "@reduxjs/toolkit/query/react";
import type { Component } from "../../types/component";
import { apiBaseQuery } from "../../../shared/misc/baseApi.ts";

export const componentsApi = createApi({
  reducerPath: "componentsApi",
  baseQuery: apiBaseQuery,
  endpoints: (builder) => ({
    getComponents: builder.query<Component[], void>({
      query: () => "components",
    }),
  }),
});

export const { useGetComponentsQuery } = componentsApi;
