import { createSlice, PayloadAction } from "@reduxjs/toolkit";

interface PopupMessage {
  isVisible: boolean;
  message: Array<string>;
  type: "success" | "error" | null;
}

interface LoadingBackground {
  show: boolean;
  requestCount: number;
}

interface AppSlice {
  popupMessage: PopupMessage;
  loadingBackground: LoadingBackground;
  isAuthenticated: boolean | null;
}

const initialState: AppSlice = {
  popupMessage: {
    isVisible: false,
    message: [],
    type: null,
  },
  loadingBackground: {
    show: false,
    requestCount: 0,
  },
  isAuthenticated: null,
};

const appSlice = createSlice({
  name: "app",
  initialState,
  reducers: {
    openPopupMessage: (
      state,
      action: PayloadAction<{ message: string; type: "success" | "error" }>,
    ) => {
      state.popupMessage.isVisible = true;
      state.popupMessage.message.push(action.payload.message);
      state.popupMessage.type = action.payload.type;
    },
    closePopupMessage: (state) => {
      state.popupMessage.isVisible = false;
      state.popupMessage.message = initialState.popupMessage.message;
      state.popupMessage.type = initialState.popupMessage.type;
    },
    showLoadingBackground: (state) => {
      if (state.loadingBackground.requestCount === 0) {
        state.loadingBackground.show = true;
      }
      state.loadingBackground.requestCount++;
    },
    hideLoadingBackground: (state) => {
      state.loadingBackground.requestCount--;
      if (state.loadingBackground.requestCount === 0) {
        state.loadingBackground.show = false;
      }
    },
    setIsAuthenticated: (state, action: PayloadAction<boolean>) => {
      state.isAuthenticated = action.payload;
    },
  },
});

export const {
  openPopupMessage,
  closePopupMessage,
  showLoadingBackground,
  hideLoadingBackground,
  setIsAuthenticated,
} = appSlice.actions;

export default appSlice.reducer;
