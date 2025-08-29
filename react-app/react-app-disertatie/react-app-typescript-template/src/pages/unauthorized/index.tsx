import DoNotTouchIcon from "@mui/icons-material/DoNotTouch";
import { CustomText } from "../../components/common/CustomText";
import { useNavigate } from "react-router-dom";
import { CustomButton } from "../../components/common/CustomButton";
import { Routes } from "../../constants/routes";
import { PageWrapper } from "../../components/common/PageWrapper";
import { CoverBox } from "../../components/common/CoverBox";

export default function UnauthorizedPage() {
  const navigation = useNavigate();
  return (
    <PageWrapper>
      <CoverBox
        display="flex"
        alignItems="center"
        justifyContent="center"
        gap={1}
        flexDirection="column"
        data-testid="unauthorised-page"
      >
        <DoNotTouchIcon sx={{ fontSize: "10rem" }} color="warning" />
        <CustomText variant="h4" color="blue">
          Nu aveti acces in aceasta pagina!
        </CustomText>
        <CustomButton onClick={() => navigation(Routes.default)}>
          home
        </CustomButton>
      </CoverBox>
    </PageWrapper>
  );
}
