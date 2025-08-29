import { useAppDispatch } from "../useAppDispatch";
import { useAppSelector } from "../useAppSelector";
import { useEffect, useState } from "react";

export const useFetchTest = () => {
  // This hook ensures that fetchData will be saved once the api has been called once
  // and will not re-call the api every time as long as the session is active
  // and refetch data is not in use
  // It is useful for data that does not change often
  // and remains the same during the application session
  //------- Uncomment the code below and change the redux state with your state---------
  // const dispatch = useAppDispatch();
  // const { data } = useAppSelector((state) => state.test);
  // const [refetch, setRefetch] = useState<boolean>(false);
  // useEffect(() => {
  //   (async () => {
  //     if (!data && || refetch) {
  //       const response = await fetchData();
  //       if (response) {
  //         dispatch(setFetchData(response));
  //       }
  //       setRefetch(false);
  //     }
  //   })();
  // }, [data, refetch]);
  // const refetchData = () => setRefetch(true);
  // return { data, refetchData };
};
