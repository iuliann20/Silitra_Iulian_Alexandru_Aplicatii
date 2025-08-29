import { BrowserRouter } from "react-router-dom";
import { Box } from "@mui/material";
import PopupMessage from "./components/layout/PopupMessage";
import LoadingBackground from "./components/layout/LoadingBackground";
import AppRoutes from "./routing/AppRoutes";
import { Fragment } from "react";
import Sidebar from "./components/layout/Sidebar";
import { AppInfoBar } from "./components/layout/AppInfoBar";
import { useAuthentication } from "./hooks/useAuthentication";
import { useAppSelector } from "./hooks/useAppSelector";

function App() {
  const isAuthenticated = useAuthentication();
  const { isAuthenticated: isAuthState } = useAppSelector((s) => s.app);

  if (isAuthenticated == null) {
    return <LoadingBackground forceShow={true} />;
  }

  return (
    <BrowserRouter>
      <Box
        display="flex"
        width="100vw"
        height="100vh"
        position="relative"
        overflow="hidden"
        boxSizing="border-box"
      >
        <Fragment>
          <PopupMessage />
          <LoadingBackground />
          {isAuthState && <Sidebar />}
          <Box
            display="flex"
            flexDirection="column"
            height="100%"
            width="100%"
            overflow="hidden"
          >
            {isAuthState && <AppInfoBar />}
            <AppRoutes />
          </Box>
        </Fragment>
      </Box>
    </BrowserRouter>
  );
}

export default App;
