import { CustomText } from "../../components/common/CustomText";
import { PageWrapper } from "../../components/common/PageWrapper";
import { useEffect } from "react";
import { useNavigate } from "react-router-dom";

export default function HomePage() {
  const navigate = useNavigate();
  useEffect(() => { navigate("/catalog", { replace: true }); }, []);
  return (
    <PageWrapper alignItems="center" justifyContent="center">
      <CustomText variant="h6">HomePage page</CustomText>
    </PageWrapper>
  );
}

