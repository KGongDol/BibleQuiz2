<?php
    include("../dbconn.php");

    $id     = mysqli_real_escape_string($con, trim($_POST['Input_Id']));
    $acType = (int)$_POST['Input_AcType'];

    $sql    = "SELECT no, id, nickname, accountType FROM BG_User WHERE id = '$id' AND accountType = '$acType' LIMIT 1";
    $result = mysqli_query($con, $sql);
    $count  = mysqli_num_rows($result);

    if ($count > 0)
    {
        // 이미 가입되어 있는 유저
        $row      = mysqli_fetch_assoc($result);
        $userNo   = (int)$row['no'];
        $nickname = mysqli_real_escape_string($con, $row['nickname']);

        // 삭제 요청한 아이디인지 검사
        $sql2         = "SELECT no FROM BG_DeleteAccount WHERE DA_UserNo = '$userNo' AND DA_Id = '$id' AND DA_Nickname = '$nickname' LIMIT 1";
        $deleteResult = mysqli_query($con, $sql2);
        $deleteCount  = mysqli_num_rows($deleteResult);

        $JSON['data'] = $row;
        $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);

        if ($deleteCount > 0)
        {
            // 삭제 요청한 계정의 경우
            echo $output;
            echo "Delete Requested";
        }
        else
        {
            // 정상적인 계정의 경우
            echo $output;
            echo "Exist Account";
        }
    }
    else
    {
        // 등록되지 않은 유저
        echo "UnRegistered";
    }

    mysqli_close($con);
?>
