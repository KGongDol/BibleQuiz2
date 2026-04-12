<?php
    include("../dbconn.php");

    $sql = "SELECT current_date as time";
    $result =mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);

    $now = $row['time'];

    $sql = "SELECT set_daily FROM BG_Setting";
    $result =mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);

    $lastTime = $row['set_daily'];

    $str_now = strtotime($now);
    $str_last = strtotime($lastTime);

    if($str_now > $str_last)
    {
        // 업데이트 ( Daily Data 다 0 으로 초기화 )
        echo "데일리초기화";
        $sql = "UPDATE BG_User SET dailyScore = 0, dailyQuizNum = 0, dailyGetTalent = 0, dailyGetHeart = 0";
        $result = mysqli_query($con, $sql);
        
        if($result != null)
        {
            $result = null;

            $sql = "UPDATE BG_Setting SET set_daily = '$now'";
            $result= mysqli_query($con, $sql);
            if($result != null)
                echo "Success_0";
        }
    }
    else if($str_now == $str_last)
    {
        // 시간이 같은 경우
        echo "Success_1";
        
    }
    else
    {
        // 시간이 이전
        echo "Success_2";
    }
//------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    $sql = "SELECT set_weekly FROM BG_Setting";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    $lastTime = $row['set_weekly'];
    // 주간 점수는 월요일 자정 00:00이 넘어가면 초기화

    // 이번주 월요일을 기준으로 지난 마지막 업데이트가 그 전일 경우 업데이트

    // 오늘을 기준으로 이번주 월요일의 날짜를 찾는다.
    $yoil = array("일","월","화","수","목","금","토");
    $today = $yoil[date('w', strtotime($now))];
    if($today == "월")
    {
        // 계산안함
        $monday = strtotime($now);
    }
    else if($today == "화")
    {
        // 1일 빼기
        $monday = strtotime($now."-1 days");
    }
    else if($today == "수")
    {
        $monday = strtotime($now."-2 days");
    }
    else if($today == "목")
    {
        $monday = strtotime($now."-3 days");
    }
    else if($today == "금")
    {
        $monday = strtotime($now."-4 days");
    }
    else if($today == "토")
    {
        $monday = strtotime($now."-5 days");
    }
    else if($today == "일")
    {
        $monday = strtotime($now."-6 days");
    }
    
    $str_now = $monday;
    //$str_now = strtotime($str_now);
    $str_last = strtotime($lastTime);
    // echo "<br>";
    // echo date('Y-m-d', $str_now);
    // echo "<br>";
    // echo date('Y-m-d', $str_last);

    // echo "<br>";
    // echo $monday;
    // echo "<br>";
    // echo $str_last;
    // echo "<br>";

    $now = date('Y-m-d', $str_now);
    $lastTime = date('Y-m-d', $str_last);

    if($now > $lastTime)
    {
        // 업데이트 (주간 Data 다 0 으로 초기화 )
        echo "초기화";

        $sql = "UPDATE BG_User SET weeklyScore = 0, weeklyQuizNum = 0";
        $result = mysqli_query($con, $sql);

        if($result != null)
        {
            $result = null;

            $sql = "UPDATE BG_Setting SET set_weekly = '$now'";
            $result= mysqli_query($con,$sql);
            if($result != null)
                echo "Success_3";
        }
    }
    else if($now == $lastTime)
    {
        // 시간이 같은 경우
        echo "주간 시간이 같음";
        echo "Success_4";
    }
    else
    {
        // 시간이 이전
        echo "Success_5";
    }

    mysqli_close($con);
?>