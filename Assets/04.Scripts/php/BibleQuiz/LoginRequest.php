<?php
    include("../dbconn.php");

    $id = trim($_POST['Input_Id']);
    $pw = trim($_POST['Input_PW']);

    $sql = "SELECT * FROM BG_User WHERE id = '$id'";
    $result = mysqli_query($con, $sql);

    if(!$result)
    {
        // 아이디가 조회되지 않는 경우
        echo "ID does not exist";
        die("ID does not exist");
    }
    else
    {
        $user  = mysqli_fetch_assoc($result);
        $count = mysqli_num_rows($result);

        if($count < 1)
        {
            // 아이디가 조회되지 않는 경우
            echo "ID does not exist";
            die("ID does not exist");
        }
        else
        {
            // 아이디가 조회되는 경우
            $sql = "SELECT PASSWORD('$pw') AS pass";
            $result = mysqli_query($con, $sql);
            $row = mysqli_fetch_assoc($result);
            $password = $row['pass']; // 사용자가 입력한 패스워드 암호화
            
            // 패스워드 비교
            if($user['pw'] === $password)
            {
                // 비밀번호가 일치하는 경우
                $JSON['user'] = $user;
                $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
                echo $output;
                echo "\n";
                echo "GetUserInfoSuccess";
                
                mysqli_close($con);
            }
            else
            {
                // 비밀번호가 일치하지 않는 경우
                echo "Password does not match";
                die("Password does not match");
            }            
        }
    }
?>