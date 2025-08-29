import { configureStore } from "@reduxjs/toolkit";
import { render } from "@testing-library/react";
import { Provider } from "react-redux";
import { combineReducers } from "redux";
import React from "react";

import appReducer from "../store/redux/slices/appSlice";

const rootReducer = combineReducers({
  app: appReducer,
});

export const createMockStore = (preloadedState: any = {}) => {
  return configureStore({
    reducer: rootReducer,
    preloadedState,
    devTools: false,
  });
};

export const renderWithProviders = (
  ui: React.ReactElement,
  {
    preloadedState = {},
    store = createMockStore(preloadedState),
    ...renderOptions
  } = {},
) => {
  function Wrapper({ children }: { children: React.ReactNode }) {
    return <Provider store={store}>{children}</Provider>;
  }

  return render(ui, { wrapper: Wrapper, ...renderOptions });
};
