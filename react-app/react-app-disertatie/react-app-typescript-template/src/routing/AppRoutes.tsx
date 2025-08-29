import { Route, Routes as RouterRoutes } from "react-router-dom";
import { Suspense } from "react";
import { routesData } from "./data";
import LoadingBackground from "../components/layout/LoadingBackground";

export default function AppRoutes() {
  return (
    <Suspense fallback={<LoadingBackground forceShow />}>
      <RouterRoutes>
        {routesData(null).map((e, index) => (
          <Route key={index} path={e.route} element={<e.PageComponent />} />
        ))}
      </RouterRoutes>
    </Suspense>
  );
}
