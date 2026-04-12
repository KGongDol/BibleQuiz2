<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_No'];
    $id = $_POST['Input_Id'];
    $nickName = $_POST['Input_Nickname'];

    if(!isset($_POST['Input_No']) || !isset($_POST['Input_Id']) || !isset($_POST['Input_Nickname']))
    {
        echo "계정삭제는 애플리케이션에서 진행해주시기 바랍니다.";
        exit;
    }

    //-------------------------------------------------------------------------------------------------------------------------
    // 회원정보가 맞는지 조회하기.
    $sql = "SELECT * FROM BG_User WHERE no = '$userNo' AND id = '$id' AND nickname = '$nickName'";
    $resultFind = mysqli_query($con, $sql);
    $findCount = mysqli_num_rows($resultFind);

    if($findCount < 1)
    {
        // 회원정보가 올바르게 조회되지 않으므로 계정삭제 절차를 취소
        exit;
    }

    //-------------------------------------------------------------------------------------------------------------------------
    // 우선 이미 있는지 조회
    $sql = "SELECT * FROM BG_DeleteAccount WHERE DA_UserNo = '$userNo' AND DA_Id = '$id' AND DA_Nickname = '$nickName' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);
    
    if($count > 0)
    {
        // 이미 회원탈퇴를 신청한 경우
        mysqli_close($con);
        exit;    
    }

    //-------------------------------------------------------------------------------------------------------------------------
    // 계정삭제 정보 등록
    $today = date("Y-m-d");
    $sql = "INSERT INTO BG_DeleteAccount SET DA_UserNo = '$userNo', DA_Id = '$id', DA_Nickname = '$nickName', DA_Date = '$today' ";
    $resultDelete = mysqli_query($con, $sql);
    if($resultDelete != null)
    {
        echo "Success";
    }

?>