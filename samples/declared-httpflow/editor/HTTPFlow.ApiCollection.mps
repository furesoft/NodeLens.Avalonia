<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="b703ea3f-a5f6-474d-8ffe-70a8bc1718ca" name="HTTPFlow.ApiCollection">
  <nodes>
    <node id="6852c915-8444-4866-9ed6-a8e53a7da5f5" concept="Editor.Notation">
      <properties>
        <conceptKey>HTTPFlow.ApiCollection</conceptKey>
        <variant>default</variant>
      </properties>
      <children role="root">
            <node id="a6ff20be-aafa-4cac-a9b2-144a259d3a07" concept="Editor.Sequence">
              <children role="cells">
                        <node id="04bbe740-0c9f-4a45-99e4-7dffe2245fb1" concept="Editor.Line">
                          <children role="cells">
                                        <node id="a35cf138-d4bb-4491-be7b-e8e07ba85b0a" concept="Editor.Keyword">
                                          <properties>
                                            <text>API</text>
                                          </properties>
                                        </node>
                                        <node id="0948a454-f8b4-41ba-aebb-2c152ac77534" concept="Editor.Space" />
                                        <node id="aeca9633-856e-4924-af11-da0d8f5f32cc" concept="Editor.Property">
                                          <properties>
                                            <slot>name</slot>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="27572221-feba-4cfd-b8f9-66ffc1c6a40d" concept="Editor.Indent">
                          <children role="cells">
                                        <node id="07a663c9-02aa-4060-ac9b-c7fb228e64ca" concept="Editor.Children">
                                          <properties>
                                            <slot>requests</slot>
                                            <emptyText>+ Request</emptyText>
                                            <spacing>1</spacing>
                                            <stacked>True</stacked>
                                            <gaps>BetweenGroups</gaps>
                                          </properties>
                                        </node>
                          </children>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
