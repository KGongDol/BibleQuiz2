<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $churchNo = $_POST['Input_ChurchNo'];

    $sql = "SELECT * FROM BG_Church WHERE commu_no = '$churchNo' ";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    $curMem = $row['commu_curmember'];
    $maxMem = $row['commu_maxmember'];

    if($curMem >= $maxMem)
    {
        echo "Success";
    }
    else
    {
        $sql = "SELECT * FROM BG_User WHERE no = '$userNo' ";
        $result = mysqli_query($con,$sql);
        $row = mysqli_fetch_assoc($result);
        $userChurch = $row['church'];

        if($userChurch > 1)
        {
            echo $userChurch;
            // 이미 다른 공동체에 가입되어 있는 상태
            echo "Success";
        }
        else
        {
            $sql = "UPDATE BG_User SET church = '$churchNo', Devotion = 0 WHERE no = '$userNo' ";
            $result = mysqli_query($con, $sql);

            // 가입시킨 사람의 모든 가입신청서 삭제하기
            $sql = "DELETE FROM BG_Apply WHERE apply_applicant = '$userNo' ";
            $result = mysqli_query($con, $sql);

            $sql = "SELECT * FROM BG_User WHERE church = '$churchNo' ";
            $result = mysqli_query($con,$sql);
            $count = mysqli_num_rows($result);
            
            $sql = "UPDATE BG_Church SET commu_curmember = '$count' WHERE commu_no = '$churchNo'";
            mysqli_query($con, $sql);

            // 추후 승낙 메세지 우편으로 보내기
            echo "Success";
        }
    }

    mysqli_close($con);
?>