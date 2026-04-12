<?php
    // include("../dbconn.php");
    // $curLevel;
    // $exp;
    
    // for($i = 1; $i <= 499; $i++)
    // {
    //     $exp = CalculateNeedExp($i);
    //     $sql = "INSERT INTO BG_Exp SET exp_level = '$i', exp_exp = '$exp'";
    //     $result =mysqli_query($con,$sql);
    // }

    echo CalculateNeedExp(500);

    function CalculateNeedExp($level)
    {
        $needExp = 50;

        for($i = 1; $i <= $level; $i++)
        { 
            if (($i % 100) == 99)
            {
                $needExp += (int)($needExp * 0.5);
            }
            else if (($i % 10) == 9)
            {
                $needExp += (int)($needExp * 0.3);
            }
            else
            {
                if ($i < 10)
                    $needExp += (int)($needExp * 0.1);
                else if ($i < 100)
                {
                    $needExp += (int)($needExp * 0.01);
                }
                else if ($i < 400)
                {
                    $needExp += (int)($needExp * 0.005);
                }
            }
            echo "Level : ".$i;
            echo "<br>";
            echo "needExp : ".$needExp;
            echo "<br>";
            echo "<br>";

            //Debug.Log("유저 현재 레벨 : " + i);
            //Debug.Log("다음 레벨에 도달하기 위한 필요 경험치: " + needExp.ToString("#,##"));
        }

        return $needExp;
    }

?>