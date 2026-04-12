<?php
    include("../dbconn.php");

    $id = trim($_POST['Input_id']);
    $nickname = trim($_POST['Input_nickname']);
 
    $sql = "SELECT * FROM BG_User WHERE id = '$id' AND nickname = '$nickname' ";
    $result = mysqli_query($con, $sql);

    $count = mysqli_num_rows($result);
    if($count < 1)
    {
        echo "Not Exist";
        exit();
        mysqli_close($con);
    }

    $row = mysqli_fetch_assoc($result);

    if($row['no'] < 0)
    {
        echo "Not Exist";
        exit();
        mysqli_close($con);
    }

    
    $church = $row['church'];
    $churchNo = $row['church'];
    $sql = "SELECT commu_name as church FROM BG_Church WHERE commu_no = '$church' ";
    $result = mysqli_query($con, $sql);

    $row2 = mysqli_fetch_assoc($result);
    $church = $row2['church'];
    echo $churchNo.'<br>'.$church.'<br>';

    $todayFirstAccess = true;
    // 마지막 접속날짜와 현재날짜가 다르다면...
    // 마지막 접속날짜를 업데이트 해주고 todayFirstAccess 를 true로 해서 전달... 플레이타임도 초기화하기

    // 마지막 접속날짜와 현재날짜가 같다면...
    // todayFirstAccess 를 false로 해서 전달...
    $today = date("Y-m-d");

    if($row['LastAccess'] != $today)
    {
        $sql = "UPDATE BG_User SET LastAccess = '$today', PlayTime = 0 WHERE id = '$id' AND nickname = '$nickname' ";
        mysqli_query($con,$sql);
        $todayFirstAccess = true;
        $row['PlayTime'] = 0;
    }
    else
    {
        $todayFirstAccess = false;
    }

    // 넌센스 퀴즈 날짜 가져오기
    $missionJson = json_decode($row['Mission'], true);
    if($today > $missionJson['Nonsense'])
    {
        $nonsense = false; // 금일 아직 넌센스 퀴즈 수행 안함.
    }
    else
    {
        $nonsense = true; // 금일 이미 넌센스 퀴즈를 수행함.
    }

    $JSON['data'] = $row;
    $JSON['data']['FirstAccess'] = $todayFirstAccess;
    $JSON['data']['church'] = $church;
    $JSON['data']['churchNo'] = $churchNo;
    $JSON['data']['Nonsense'] = $nonsense;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";

    mysqli_close($con);
?>