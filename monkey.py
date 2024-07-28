import os
import configparser
import tkinter as tk
from tkinter import messagebox, filedialog
import win32gui
from datetime import datetime, timedelta

# 默认设置
default_settings = {
    "isTransparent": 1, # 是否透明 1: 是 0: 否
    "isNightMode": 0, # 是否夜班模式 1: 是 0: 否
    "isShowPriceNote": 1, # 是否显示薪资提示词: 是 0: 否
    "Separator": " | ", # 分隔符
    "OffWorkNote": "距离下班还有", # 下班提示词
    "WorkPercentageNote": "已经上班", # 已上班百分比提示词
    "PriceNote": "赚米¥", # 薪资提示词
    "backgroundColor": "#383838", # 背景颜色
    "textColor": "white", # 文字颜色
    "OffWorkDecimal": 0, # 下班提示词保留小数点
    "WorkPercentageDecimal": 2, # 已上班百分比提示词保留小数点
    "PriceDecimal": 2, # 薪资提示词保留小数点
    "startTime": "09:00", # 开始时间
    "endTime": "21:00", # 结束时间
    "MoneyMoney": 100, # 马喽日薪
    "refreshInterval": 100 # 刷新间隔(ms) 默认100ms
}

settings = default_settings.copy()

# 配置文件路径
config_file = "settings.ini"

# 读取配置文件
def load_settings():
    global settings
    config = configparser.ConfigParser()
    if os.path.exists(config_file):
        config.read(config_file, encoding="utf-8")
        for key in settings:
            if config.has_option("Settings", key):
                if key in ["isTransparent", "isNightMode", "isShowPriceNote", "OffWorkDecimal", "WorkPercentageDecimal", "PriceDecimal", "MoneyMoney", "refreshInterval"]:
                    settings[key] = int(config.get("Settings", key))
                else:
                    settings[key] = config.get("Settings", key)
    else:
        save_settings()

# 保存配置文件
def save_settings():
    config = configparser.ConfigParser()
    config["Settings"] = {k: str(v) for k, v in settings.items()}
    with open(config_file, "w", encoding="utf-8") as configfile:
        config.write(configfile)

# 启动器界面
class Launcher(tk.Tk):
    def __init__(self):
        super().__init__()
        self.title("Monkey Info Bar Launcher")
        self.geometry("400x600")

        tk.Label(self, text="是否透明").grid(row=0, column=0, sticky="w")
        self.isTransparent = tk.IntVar(value=settings["isTransparent"])
        tk.Checkbutton(self, variable=self.isTransparent).grid(row=0, column=1)

        tk.Label(self, text="是否夜班模式").grid(row=1, column=0, sticky="w")
        self.isNightMode = tk.IntVar(value=settings["isNightMode"])
        tk.Checkbutton(self, variable=self.isNightMode).grid(row=1, column=1)

        tk.Label(self, text="是否显示薪资提示词").grid(row=2, column=0, sticky="w")
        self.isShowPriceNote = tk.IntVar(value=settings["isShowPriceNote"])
        tk.Checkbutton(self, variable=self.isShowPriceNote).grid(row=2, column=1)

        tk.Label(self, text="分隔符").grid(row=3, column=0, sticky="w")
        self.Separator = tk.Entry(self)
        self.Separator.insert(0, settings["Separator"])
        self.Separator.grid(row=3, column=1)

        tk.Label(self, text="下班提示词").grid(row=4, column=0, sticky="w")
        self.OffWorkNote = tk.Entry(self)
        self.OffWorkNote.insert(0, settings["OffWorkNote"])
        self.OffWorkNote.grid(row=4, column=1)

        tk.Label(self, text="已上班百分比提示词").grid(row=5, column=0, sticky="w")
        self.WorkPercentageNote = tk.Entry(self)
        self.WorkPercentageNote.insert(0, settings["WorkPercentageNote"])
        self.WorkPercentageNote.grid(row=5, column=1)

        tk.Label(self, text="薪资提示词").grid(row=6, column=0, sticky="w")
        self.PriceNote = tk.Entry(self)
        self.PriceNote.insert(0, settings["PriceNote"])
        self.PriceNote.grid(row=6, column=1)

        tk.Label(self, text="背景颜色").grid(row=7, column=0, sticky="w")
        self.backgroundColor = tk.Entry(self)
        self.backgroundColor.insert(0, settings["backgroundColor"])
        self.backgroundColor.grid(row=7, column=1)

        tk.Label(self, text="文字颜色").grid(row=8, column=0, sticky="w")
        self.textColor = tk.Entry(self)
        self.textColor.insert(0, settings["textColor"])
        self.textColor.grid(row=8, column=1)

        tk.Label(self, text="下班提示词保留小数点").grid(row=9, column=0, sticky="w")
        self.OffWorkDecimal = tk.Entry(self)
        self.OffWorkDecimal.insert(0, settings["OffWorkDecimal"])
        self.OffWorkDecimal.grid(row=9, column=1)

        tk.Label(self, text="已上班百分比提示词保留小数点").grid(row=10, column=0, sticky="w")
        self.WorkPercentageDecimal = tk.Entry(self)
        self.WorkPercentageDecimal.insert(0, settings["WorkPercentageDecimal"])
        self.WorkPercentageDecimal.grid(row=10, column=1)

        tk.Label(self, text="薪资提示词保留小数点").grid(row=11, column=0, sticky="w")
        self.PriceDecimal = tk.Entry(self)
        self.PriceDecimal.insert(0, settings["PriceDecimal"])
        self.PriceDecimal.grid(row=11, column=1)

        tk.Label(self, text="开始时间").grid(row=12, column=0, sticky="w")
        self.startTime = tk.Entry(self)
        self.startTime.insert(0, settings["startTime"])
        self.startTime.grid(row=12, column=1)

        tk.Label(self, text="结束时间").grid(row=13, column=0, sticky="w")
        self.endTime = tk.Entry(self)
        self.endTime.insert(0, settings["endTime"])
        self.endTime.grid(row=13, column=1)

        tk.Label(self, text="日薪").grid(row=14, column=0, sticky="w")
        self.MoneyMoney = tk.Entry(self)
        self.MoneyMoney.insert(0, settings["MoneyMoney"])
        self.MoneyMoney.grid(row=14, column=1)

        tk.Label(self, text="刷新间隔(ms)").grid(row=15, column=0, sticky="w")
        self.refreshInterval = tk.Entry(self)
        self.refreshInterval.insert(0, settings["refreshInterval"])
        self.refreshInterval.grid(row=15, column=1)

        tk.Button(self, text="启动", command=self.start_program).grid(row=16, column=0, columnspan=2, pady=10)
    
    def start_program(self):
        settings["isTransparent"] = self.isTransparent.get()
        settings["isNightMode"] = self.isNightMode.get()
        settings["isShowPriceNote"] = self.isShowPriceNote.get()
        settings["Separator"] = self.Separator.get()
        settings["OffWorkNote"] = self.OffWorkNote.get()
        settings["WorkPercentageNote"] = self.WorkPercentageNote.get()
        settings["PriceNote"] = self.PriceNote.get()
        settings["backgroundColor"] = self.backgroundColor.get()
        settings["textColor"] = self.textColor.get()
        settings["OffWorkDecimal"] = int(self.OffWorkDecimal.get())
        settings["WorkPercentageDecimal"] = int(self.WorkPercentageDecimal.get())
        settings["PriceDecimal"] = int(self.PriceDecimal.get())
        settings["startTime"] = self.startTime.get()
        settings["endTime"] = self.endTime.get()
        settings["MoneyMoney"] = int(self.MoneyMoney.get())
        settings["refreshInterval"] = int(self.refreshInterval.get())

        save_settings()

        self.destroy()
        start_monkey_info_bar()

def getWindowTaskbarInfo():
    global m_hTaskbar, m_hBar, m_hMin, taskBarInfo
    m_hTaskbar = win32gui.FindWindow("Shell_TrayWnd", None)
    m_hBar = win32gui.FindWindowEx(m_hTaskbar, 0, "ReBarWindow32", None)
    m_hMin = win32gui.FindWindowEx(m_hBar, 0, "MSTaskSwWClass", None)
    taskBarInfo = win32gui.GetWindowRect(m_hBar)
    return taskBarInfo

class MonkeyInfoBar(tk.Tk):
    def __init__(self):
        super().__init__()
        self.wm_attributes('-topmost', 1)
        if settings["isTransparent"] == 1:
            self.wm_attributes('-transparentcolor', settings["backgroundColor"])
        else:
            self.wm_attributes('-transparentcolor', 'black')

        self.configure(bg=settings["backgroundColor"])
        self.overrideredirect(True)

        self.l1 = tk.Label(self, text="", bg=settings["backgroundColor"], fg=settings["textColor"], anchor="e", justify="right")
        self.l1.pack(fill=tk.X, expand=True, side=tk.RIGHT)

        self.start_time = datetime.strptime(settings["startTime"], "%H:%M").time()
        self.end_time = datetime.strptime(settings["endTime"], "%H:%M").time()
        self.total_duration = datetime.combine(datetime.today(), self.end_time) - datetime.combine(datetime.today(), self.start_time)

        global m_hBar, taskBarInfo, m_hTaskbar
        m_hTaskbar = win32gui.FindWindow("Shell_TrayWnd", None)
        m_hBar = win32gui.FindWindowEx(m_hTaskbar, 0, "ReBarWindow32", None)

        self.refreshInfoBar()

    def refreshInfoBar(self):
        global taskBarInfo
        taskBarInfo = getWindowTaskbarInfo()
        
        self.wm_attributes('-topmost', 1)
        new_x = taskBarInfo[2] - self.winfo_reqwidth() - 20
        new_y = taskBarInfo[1] + 10
        self.geometry(f"{self.winfo_reqwidth()}x{self.winfo_reqheight()}+{new_x}+{new_y}")

        now = datetime.now().time()
        current_time = datetime.combine(datetime.today(), now)
        end_time = datetime.combine(datetime.today(), self.end_time)
        time_left = end_time - current_time if end_time > current_time else timedelta(0)
        time_left = time_left - timedelta(microseconds=time_left.microseconds)

        elapsed_time = current_time - datetime.combine(datetime.today(), self.start_time)
        percentage = min(elapsed_time / self.total_duration, 1) if elapsed_time > timedelta(0) else 0
        multiplied_percentage = percentage * settings["MoneyMoney"]

        showStr = ""
        showStr += (f"{settings['OffWorkNote']}{time_left}"
                    f"{settings['Separator']}"
                    f"{settings['WorkPercentageNote']}{percentage:.{settings['WorkPercentageDecimal']}%}")

        if settings["isShowPriceNote"] == 1:
            showStr += (
            f"{settings['Separator']}"
            f"{settings['PriceNote']}{multiplied_percentage:.2f}")

        self.l1.config(text=showStr)
        self.after(settings["refreshInterval"], self.refreshInfoBar)

def start_monkey_info_bar():
    app = MonkeyInfoBar()
    app.mainloop()

if __name__ == "__main__":
    load_settings()
    Launcher().mainloop()


