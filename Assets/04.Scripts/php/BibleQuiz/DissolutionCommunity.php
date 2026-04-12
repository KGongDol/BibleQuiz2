<?php
    include("../dbconn.php");

    $commuNo = $_POST['Input_CommuNo'];

    // 모든 회원 탈퇴시키기
    $sql = "UPDATE BG_User SET church = 1 WHERE church = '$commuNo' ";
    $result= mysqli_query($con, $sql);

    if($result != null)
    {
        $result = null;
        // 모든 지원요청 삭제하기
        $sql = "DELETE FROM BG_Apply WHERE apply_communityid = '$commuNo' ";
        $result = mysqli_query($con, $sql);

        if($result != null)
        {
            $result = null;
            $sql = "DELETE FROM BG_Church WHERE commu_no = '$commuNo' ";
            $result = mysqli_query($con, $sql);
            
            if($result != null)
            {
                echo "Success";
            }
        }
    }
?>