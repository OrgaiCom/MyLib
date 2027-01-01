import xml.etree.ElementTree as ET
import re

with open(r".\MyLib\bin\Release\MyLib.xml", "r", encoding="utf-8") as f:
    xml_content = f.read()

root = ET.fromstring(xml_content)

markdown_output = "# MyLib リファレンスマニュアル\n\n"
markdown_output += "このドキュメントは、MyLib ライブラリのクラスとメソッドのリファレンスです。\n\n"

for member in root.findall('.//member'):
    name = member.get('name')
    summary_element = member.find('summary')
    summary = summary_element.text.strip() if summary_element is not None and summary_element.text is not None else "説明なし"

    if name.startswith('T:'):
        # Class
        class_name = name[name.find(':') + 1:]
        markdown_output += f"## クラス: `{class_name}`\n\n"
        markdown_output += f"{summary}\n\n"
    elif name.startswith('M:'):
        # Method
        full_method_name = name[name.find(':') + 1:]
        method_signature = full_method_name[full_method_name.find('.') + 1:]
        method_name_only = method_signature.split('(')[0]

        param_types = []
        if '(' in method_signature:
            # Extract parameter string (e.g., "System.String,System.Int32")
            param_str_match = re.search(r'\((.*)\)', method_signature)
            if param_str_match:
                param_str = param_str_match.group(1)
                if param_str:
                    # Split type names and get the last part (e.g., "String", "Int32")
                    param_types = [pt.split('.')[-1] for pt in param_str.split(',')]

        markdown_output += f"### メソッド: `{method_name_only}`\n\n"
        markdown_output += f"**概要:** {summary}\n\n"

        params = member.findall('param')
        if params:
            markdown_output += "**パラメータ:**\n\n"
            for i, param in enumerate(params):
                param_name = param.get('name')
                param_desc = param.text.strip() if param.text is not None else "説明なし"
                param_type = param_types[i] if i < len(param_types) else "不明"
                markdown_output += f"- `{param_name}` (`{param_type}`): {param_desc}\n"
            markdown_output += "\n"

        returns_element = member.find('returns')
        if returns_element is not None and returns_element.text is not None:
            returns_desc = returns_element.text.strip()
            markdown_output += f"**戻り値:** {returns_desc}\n\n"
        markdown_output += "---\n\n" # Separator for methods

# このスクリプトは、生成されたMarkdownを標準出力に出力します。
# ファイルに保存する場合は、以下の行を有効にしてください。
with open(r".\MyLib_Reference_Manual.md", "w", encoding="utf-8") as f:
    f.write(markdown_output)

