<?php

    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $JSON['data']['Commu_Alarm'] = 0;
    $JSON['data']['Mail_Alarm']  = 0;
    
    // 공동체확인
    $sql = "SELECT * FROM BG_User WHERE no = '$userNo'";
    $userDataResult = mysqli_query($con,$sql);
    $userDataRow = mysqli_fetch_assoc($userDataResult);

    if($userDataRow['church'] > 1)
    {
        $churchNo = $userDataRow['church'];
        $sql = "SELECT * FROM BG_Church WHERE commu_no = '$churchNo' ";
        $commuDataResult = mysqli_query($con,$sql);
        $commuDataRow = mysqli_fetch_assoc($commuDataResult);
        
        // 공동체의 리더라면...
        if($commuDataRow['commu_leaderno'] == $userNo)
        {
            // 공동체에 아직 처리하지 않은 지원서가 있는지 확인
            $sql = "SELECT * FROM BG_Apply WHERE apply_communityid = '$churchNo' ";
            $applyDataResult = mysqli_query($con,$sql);
            $applyDataCount = mysqli_num_rows($applyDataResult);

            if($applyDataCount > 0)
            {
                // 공동체 알람
                $JSON['data']['Commu_Alarm'] = 1;
            }        
        }
    }

    // 읽지 않은 메일 확인
    $sql = "SELECT * FROM BG_Mail WHERE mail_receive = '$userNo' AND mail_read = 0 ";
    $mailDataResult = mysqli_query($con,$sql);
    $mailDataRow = mysqli_num_rows($mailDataResult);
    if($mailDataRow > 0)
    {
        // 메일 알람
        $JSON['data']['Mail_Alarm'] = 1;
    }

    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
    mysqli_close($con);
    exit;
?>