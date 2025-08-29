import React, { PropsWithChildren, Suspense } from "react";
import LoadingBackground from "../components/layout/LoadingBackground";

const UnauthorizedPage = React.lazy(() => import("../pages/unauthorized"));

type Props = PropsWithChildren & {
  isAllowed: boolean | null | undefined;
};

export default function ProtectedRoute({ isAllowed, children }: Props) {
  if (!isAllowed) {
    return (
      <Suspense fallback={<LoadingBackground forceShow={true} />}>
        <UnauthorizedPage />
      </Suspense>
    );
  }
  return (
    <Suspense fallback={<LoadingBackground forceShow={true} />}>
      {children}
    </Suspense>
  );
}
